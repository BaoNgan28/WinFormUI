using DesignWinForm;
using DesignWinForm.Database;
using DesignWinForm.FormChild;
using DesignWinForm.moduleAI;
using Guna.UI2.WinForms;
using NAudio.Lame;
using NAudio.Wave;
using Newtonsoft.Json;
using ns1;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks; // Cần thiết cho Task
using System.Timers;
using System.Windows.Forms;

namespace DesignWinformUI
{
    public partial class frmDashboard : Form
    {
        // Biến lưu trạng thái ngày
        private DateTime _lastUpdateDate = DateTime.MinValue;
        //list sự kiện
        private List<ScheduleEvent> allSchedules;
        private List<ScheduleEventgg> allGoogleSchedules;
        private frmFrame _parentFrame;

        //xử lý âm thanh
        private WaveInEvent waveIn;
        private LameMP3FileWriter mp3Writer;
        private string fullPath = Path.Combine(Application.StartupPath, "voice_input.mp3");
        private bool _isRecording = false;

        public frmDashboard(frmFrame parentFrame)
        {
            InitializeComponent();
            _parentFrame = parentFrame;

            // 1. Cập nhật ngày tháng ban đầu
            _lastUpdateDate = DateTime.Now.Date;
            UpdateDateLabels(_lastUpdateDate);

            // 2. Cài đặt Timer đếm ngược đến nửa đêm
            tmrMidnightCheck.Tick += tmrMidnightCheck_Tick;
            tmrMidnightCheck.Interval = CalculateTimeToMidnight();
            tmrMidnightCheck.Start();

            //chỉnh con trỏ chuột
            picChoosenImage.Cursor = Cursors.Hand;
            picMicro.Cursor = Cursors.Hand;

            //gọi hàm hiển thị Upcoming Event
            UserSetting userSetting = frmFrame._db.UserSettings.Find(frmLogin.idLogin);
            string token = userSetting?.TokenHutech;
            if (token != null)
                DisplaySchedule(token);
            DisplayDeadline();
        }

        private async void frmDashboard_Load(object sender, EventArgs e)
        {
            CheckUserInfoStatus();
            // Cấu hình thanh cuộn khung Chat
            panelShowChat.VerticalScroll.SmallChange = 50;  // Tăng tốc độ cuộn
            panelShowChat.HorizontalScroll.Visible = false; // Tắt cuộn ngang
            // load ảnh picChoosenImage
            var user = Handle_DTB.gI().Users.Find(frmLogin.idLogin);
            if (user != null && user.ImageCustom != null)
                picChoosenImage.Image = ImageUtils.ByteArrayToImage(user.ImageCustom);

            await LoadTodoData();

            Task.Run(async () =>
            {
                while (string.IsNullOrEmpty(frmFrame.cauXinChaoStatic))
                {
                    await Task.Delay(100);
                }

                string fullText = frmFrame.cauXinChaoStatic;

                TitleSpan.Invoke((MethodInvoker)delegate {
                    TitleSpan.Text = "";
                });

                foreach (char item in fullText)
                {
                    if (TitleSpan.IsDisposed) return;

                    TitleSpan.Invoke((MethodInvoker)delegate
                    {
                        TitleSpan.Text += item;

                        // Kiểm tra chính xác kiểu Guna2TextBox
                        if (TitleSpan is Guna.UI2.WinForms.Guna2TextBox gunaTxt)
                        {
                            // Guna2TextBox tự động xử lý Multiline nếu được bật trong Designer
                            gunaTxt.SelectionStart = gunaTxt.Text.Length;
                            gunaTxt.ScrollToCaret();
                        }
                    });

                    await Task.Delay(30);
                }
                ExtractAndSaveTasksFromAI(fullText);

            });
        }

        // ######################################################################
        // PHẦN 1: QUẢN LÝ THỜI GIAN (DATE & TIME)
        // ######################################################################

        private void UpdateDateLabels(DateTime selectedDate)
        {
            lblYear.Text = selectedDate.Year.ToString();
            // Định dạng: Thứ..., Tháng Ngày
            lblDateWeek.Text = selectedDate.ToString("dddd, MMM dd");
        }

        private int CalculateTimeToMidnight()
        {
            DateTime now = DateTime.Now;
            DateTime tomorrow = now.AddDays(1).Date;
            DateTime targetTime = tomorrow.AddSeconds(1); // Qua ngày mới 1 giây
            TimeSpan timeRemaining = targetTime - now;

            // Đảm bảo interval ít nhất là 1 giây để tránh lỗi Timer
            return (int)Math.Max(1000, timeRemaining.TotalMilliseconds);
        }

        private void tmrMidnightCheck_Tick(object sender, EventArgs e)
        {
            tmrMidnightCheck.Stop();

            DateTime systemDate = DateTime.Now.Date;
            // Nếu đã qua ngày mới thực sự
            if (systemDate > _lastUpdateDate)
            {
                UpdateDateLabels(systemDate);
                _lastUpdateDate = systemDate;
            }

            // Reset timer cho ngày tiếp theo
            tmrMidnightCheck.Interval = CalculateTimeToMidnight();
            tmrMidnightCheck.Start();
        }

        private void monthCalendar1_DateSelected(object sender, DateRangeEventArgs e)
        {
            // Để trống theo code cũ, có thể thêm logic chọn ngày ở đây
        }

        // ######################################################################
        // PHẦN 2: TO-DO LIST (GUNA UI)
        // ######################################################################

        private async Task LoadTodoData()
        {
            try
            {
                // Xóa các control cũ trên giao diện
                flpTodoItems.Controls.Clear();

                var db = Handle_DTB.gI();
                DateTime today = DateTime.Now.Date;

                // Lấy danh sách nhiệm vụ của user hiện tại trong ngày hôm nay
                var dailyTasks = db.TodoTasks
                    .Where(t => t.UserID == frmLogin.idLogin && t.CreatedAt >= today)
                    .OrderBy(t => t.CreatedAt)
                    .ToList();

                foreach (var task in dailyTasks)
                {
                    // taskId được truyền vào tham số cuối cùng
                    AddToDoItem(task.TaskContent, task.IsCompleted ?? false, false, task.TaskID);
                }


                CalculateAndDisplayProgress();
            }
            catch (Exception)
            {
                // Bỏ qua biến 'ex' để tránh cảnh báo "declared but never used"
            }
        }
        private void AddToDoItem(string text, bool isChecked, bool focusTextBox, int? taskId = null)
        {
            // 1. Panel bao quanh
            Panel panel = new Panel
            {
                Width = 313,
                Height = 43,
                Tag = taskId // Rất quan trọng: null là thêm mới, có giá trị là cập nhật
            };

            // 2. Checkbox
            BunifuCheckbox chkBox = new BunifuCheckbox
            {
                Checked = isChecked,
                Width = 20,
                Height = 20,
                Location = new Point(0, 13)
            };

            // 3. TextBox nội dung
            Guna2TextBox txt = new Guna2TextBox
            {
                Text = text,
                Multiline = true,
                Width = 170,
                Height = 33,
                Location = new Point(20, 1),
                Font = new Font("Microsoft Sans Serif", 12),
                ForeColor = isChecked ? Color.Gray : Color.Black
            };
            Action openEdit = () => {
                if (taskId.HasValue)
                {
                    OpenEditTodoForm(taskId.Value);
                }
            };
            panel.MouseDoubleClick += (s, e) => openEdit();
            txt.MouseDoubleClick += (s, e) => openEdit();
            if (isChecked) txt.Font = new Font(txt.Font, FontStyle.Strikeout);

            // --- SỰ KIỆN QUAN TRỌNG ĐỂ LƯU DATABASE ---

            // Khi gõ nội dung xong và rời khỏi ô (Focus qua chỗ khác)
            txt.Leave += (s, e) => {
                if (!string.IsNullOrWhiteSpace(txt.Text))
                {
                    SaveOrUpdateTodo(panel, txt.Text, chkBox.Checked);
                }
            };

            // Khi nhấn Enter cũng kích hoạt lưu
            txt.KeyDown += (s, e) => {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    btnAddTodo.Focus(); // Chuyển focus để kích hoạt sự kiện Leave ở trên
                }
            };

            // Khi thay đổi trạng thái Checkbox
            chkBox.OnChange += (s, e) => {
                txt.Font = new Font(txt.Font, chkBox.Checked ? FontStyle.Strikeout : FontStyle.Regular);
                txt.ForeColor = chkBox.Checked ? Color.Gray : Color.Black;

                // Lưu ngay trạng thái hoàn thành vào DB
                SaveOrUpdateTodo(panel, txt.Text, chkBox.Checked);
                CalculateAndDisplayProgress();
            };

            // 4. Nút Xóa (BunifuImageButton)
            BunifuImageButton btnDelete = new BunifuImageButton
            {
                // Thay vì dùng Image.FromFile trực tiếp, ta xử lý bitmap
                Size = new Size(25, 25),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Location = new Point(290, 10),
                Cursor = Cursors.Hand
            };

            // --- ĐOẠN CODE XỬ LÝ TRONG SUỐT ---
            try
            {
                Bitmap bmp = new Bitmap(Setting.url_Delete_image);
                // Ép màu xanh lá (Green) trở thành trong suốt
                bmp.MakeTransparent(Color.Green);
                // Nếu màu xanh của bạn hơi khác, hãy lấy màu từ 1 pixel ở góc ảnh:
                // bmp.MakeTransparent(bmp.GetPixel(0, 0)); 
                btnDelete.Image = bmp;
            }
            catch
            {
                // Xử lý nếu không tìm thấy file
            }

            btnDelete.Click += (s, e) => {
                if (panel.Tag != null)
                {
                    var db = Handle_DTB.gI();
                    var task = db.TodoTasks.Find((int)panel.Tag);
                    if (task != null)
                    {
                        db.TodoTasks.Remove(task);
                        db.SaveChanges();
                    }
                }
                flpTodoItems.Controls.Remove(panel);
                panel.Dispose();
                CalculateAndDisplayProgress();
            };

            panel.Controls.Add(chkBox);
            panel.Controls.Add(txt);
            panel.Controls.Add(btnDelete);
            flpTodoItems.Controls.Add(panel);

            if (focusTextBox) txt.Focus();
        }
        private void OpenEditTodoForm(int taskId)
        {
            // 1. Lấy dữ liệu từ DB dựa trên taskId
            var db = Handle_DTB.gI();
            var task = db.TodoTasks.Find(taskId);

            if (task != null)
            {
                // 2. Khởi tạo Form chỉnh sửa (Giả sử bạn đặt tên là frmEditTask)
                // Bạn nên truyền taskId hoặc đối tượng task vào Constructor của Form đó
                using (frmTaskDetails editForm = new frmTaskDetails(task))
                {
                    var result = editForm.ShowDialog();

                    // 3. Nếu người dùng nhấn Lưu (DialogResult.OK)
                    if (result == DialogResult.OK)
                    {
                        // Load lại danh sách để cập nhật thay đổi
                        _ = LoadTodoData();
                    }
                }
            }
        }
        private void SaveOrUpdateTodo(Panel panel, string content, bool isCompleted)
        {
            // Nếu nội dung trống, không thực hiện lưu vào Database
            if (string.IsNullOrWhiteSpace(content)) return;

            var db = Handle_DTB.gI();
            int? currentTaskID = panel.Tag as int?;

            if (currentTaskID == null)
            {
                // TRƯỜNG HỢP: TẠO MỚI (Add)
                var newTask = new TodoTask
                {
                    UserID = frmLogin.idLogin,
                    TaskContent = content,
                    IsCompleted = isCompleted,
                    CreatedAt = DateTime.Now,
                    Category = "null",
                    EstimateMinutes = 0
                };
                db.TodoTasks.Add(newTask);
                db.SaveChanges();

                // Cập nhật lại ID vừa sinh ra vào Tag để lần sau nó trở thành Update
                panel.Tag = newTask.TaskID;
            }
            else
            {
                // TRƯỜNG HỢP: CẬP NHẬT (Update)
                var taskToUpdate = db.TodoTasks.Find(currentTaskID);
                if (taskToUpdate != null)
                {
                    taskToUpdate.TaskContent = content;
                    taskToUpdate.IsCompleted = isCompleted;

                    // Nếu hoàn thành thì lưu thời gian hoàn thành
                    if (isCompleted) taskToUpdate.CompletedAt = DateTime.Now;

                    db.SaveChanges();
                }
            }
        }
        private void TodoItem_CheckedChanged(object sender, EventArgs e)
        {
            CalculateAndDisplayProgress();

            // Xử lý hiệu ứng gạch ngang chữ
            BunifuCheckbox cb = sender as BunifuCheckbox;
            if (cb != null)
            {
                Panel rowPanel = cb.Parent as Panel;
                if (rowPanel != null)
                {
                    var txt = rowPanel.Controls.OfType<Guna2TextBox>().FirstOrDefault();
                    if (txt != null)
                    {
                        if (cb.Checked)
                        {
                            txt.Font = new Font(txt.Font, FontStyle.Strikeout);
                            txt.ForeColor = Color.Gray;
                        }
                        else
                        {
                            txt.Font = new Font(txt.Font, FontStyle.Regular);
                            txt.ForeColor = Color.Black;
                        }
                    }
                }
            }
        }

        private void CalculateAndDisplayProgress()
        {
            var allRows = flpTodoItems.Controls.OfType<Panel>().ToList();
            int total = allRows.Count;
            int completed = 0;

            foreach (Panel row in allRows)
            {
                var cb = row.Controls.OfType<BunifuCheckbox>().FirstOrDefault();
                if (cb != null && cb.Checked) completed++;
            }

            if (total > 0)
            {
                int percentage = (int)Math.Round((double)completed * 100 / total);
                ProgressTodo.Value = percentage;
            }
            else
            {
                ProgressTodo.Value = 0;
            }
        }

        // ######################################################################
        // PHẦN 3: CHAT AI SYSTEM (Đã tối ưu Singleton)
        // ######################################################################

        private void ExtractAndSaveTasksFromAI(string aiResponse)
        {
            if (string.IsNullOrEmpty(aiResponse)) return;

            // Chuyển toàn bộ việc xử lý vào luồng UI để tránh xung đột DbContext nếu cần
            if (this.InvokeRequired)
            {
                this.Invoke(new MethodInvoker(() => ExtractAndSaveTasksFromAI(aiResponse)));
                return;
            }

            try
            {
                if (aiResponse.Contains("[TASK_START]") && aiResponse.Contains("[TASK_END]"))
                {
                    int start = aiResponse.IndexOf("[TASK_START]") + "[TASK_START]".Length;
                    int end = aiResponse.IndexOf("[TASK_END]");
                    string taskData = aiResponse.Substring(start, end - start).Trim();

                    // 1. Tách các task lớn bằng dấu "|" (nếu AI dùng |) 
                    // hoặc xử lý từng dòng nếu AI dùng định dạng ; thời gian
                    string[] rawTasks = taskData.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);

                    var db = Handle_DTB.gI();
                    bool hasNewTask = false;

                    foreach (string rawContent in rawTasks)
                    {
                        // Nếu AI trả về format "Nội dung;Thời gian", ta chỉ lấy nội dung
                        string cleanContent = rawContent.Contains(";") ? rawContent.Split(';')[0] : rawContent;
                        cleanContent = cleanContent.Trim();

                        if (!string.IsNullOrEmpty(cleanContent))
                        {
                            // KIỂM TRA QUAN TRỌNG: idLogin phải > 0
                            if (frmLogin.idLogin <= 0)
                            {
                                Console.WriteLine("Lỗi: idLogin chưa được set!");
                                continue;
                            }

                            var newTask = new TodoTask
                            {
                                UserID = frmLogin.idLogin,
                                TaskContent = cleanContent,
                                IsCompleted = false,
                                CreatedAt = DateTime.Now,
                                Category = "AI_Auto",
                                EstimateMinutes = 0
                            };

                            db.TodoTasks.Add(newTask);
                            hasNewTask = true;
                        }
                    }

                    if (hasNewTask)
                    {
                        // Lưu vào Database
                        int result = db.SaveChanges();
                        Console.WriteLine($"Đã lưu thành công {result} tasks.");

                        // Load lại giao diện
                        _ = LoadTodoData();
                    }
                }
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                // Lỗi này xảy ra khi dữ liệu không khớp với ràng buộc của Database (ví dụ chuỗi quá dài)
                foreach (var eve in ex.EntityValidationErrors)
                {
                    MessageBox.Show($"Thực thể \"{eve.Entry.Entity.GetType().Name}\" lỗi: ");
                    foreach (var ve in eve.ValidationErrors)
                    {
                        MessageBox.Show($"- Thuộc tính: \"{ve.PropertyName}\", Lỗi: \"{ve.ErrorMessage}\"");
                    }
                }
            }
            catch (Exception ex)
            {
                string msg = ex.Message + (ex.InnerException != null ? "\nInner: " + ex.InnerException.Message : "");
                MessageBox.Show("Lỗi tại SaveChanges: " + msg);
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra đầu vào
            string rawMessage = txtChatBox.Text.Trim();
            if (string.IsNullOrEmpty(rawMessage)) return;

            // 2. Lấy thông tin User & Cấu hình từ Database
            var db = Handle_DTB.gI();
            User currentUser = db.Users.Find(frmLogin.idLogin);
            UserSetting userSetting = db.UserSettings.Find(frmLogin.idLogin);

            if (userSetting == null)
            {
                MessageBox.Show("Vui lòng cấu hình cài đặt người dùng trước khi sử dụng AI.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Hiển thị tin nhắn người dùng lên giao diện
            string userFullName = currentUser != null ? currentUser.FullName : "Bạn";
            string displayUserMsg = $"{userFullName}\n{rawMessage}";
            AddChatMessage(displayUserMsg, isUser: true);
            txtChatBox.Clear();

            // 4. Hiển thị hiệu ứng Loading
            Panel pnlLoading = CreateLoadingPanel();
            panelShowChat.Controls.Add(pnlLoading);
            panelShowChat.ScrollControlIntoView(pnlLoading);

            // QUAN TRỌNG: Khai báo biến response ở ngoài để cả khối try đều dùng được
            dynamic finalResponse = null;

            try
            {
                // 5. PHÂN LUỒNG XỬ LÝ LỆNH
                if (rawMessage.ToLower().Contains("sắp xếp giúp mình các task"))
                {
                    // 1. Lấy dữ liệu Task từ Database
                    var tasks = db.TodoTasks
                        .Where(t => t.UserID == frmLogin.idLogin && (t.IsCompleted == false || t.IsCompleted == null))
                        .Select(t => new {
                            t.TaskContent,
                            t.Category,
                            t.EstimateMinutes
                        }).ToList();

                    string tasksJson = JsonConvert.SerializeObject(tasks);

                    // Gọi API Optimize (Trả về AiResponse hoặc AssistantResponse)
                    finalResponse = await frmFrame.assistantService.OptimizeTasksAsync(tasksJson);
                }
                else
                {
                    string finalMessage = rawMessage + $".To day is {DateTime.Now:dd/MM/yyyy HH:mm}.";

                    // Gọi AI Service chat bình thường
                    finalResponse = await frmFrame.assistantService.ChatAsync(finalMessage, userSetting.TokenHutech);
                }

                // 7. Xử lý hiển thị kết quả
                if (pnlLoading != null) { panelShowChat.Controls.Remove(pnlLoading); pnlLoading.Dispose(); }

                if (finalResponse != null && !string.IsNullOrEmpty(finalResponse.response))
                {
                    string cleanResponse = finalResponse.response;

                    // Tách bỏ phần thông báo lỗi hệ thống nếu có
                    if (cleanResponse.Contains("(Hệ thống:"))
                    {
                        cleanResponse = cleanResponse.Split(new string[] { "(Hệ thống:" }, StringSplitOptions.None)[0].Trim();
                    }

                    AddChatMessage(cleanResponse, isUser: false);

                    // Bóc tách và lưu task nếu AI đề xuất (chỉ chạy khi chat thường)
                    if (!rawMessage.ToLower().Contains("sắp xếp"))
                    {
                        ExtractAndSaveTasksFromAI(finalResponse.response);
                    }
                }
                else
                {
                    AddChatMessage("Hệ thống AI không phản hồi. Vui lòng kiểm tra kết nối Server.", isUser: false);
                }
            }
            catch (Exception ex)
            {
                if (pnlLoading != null) { panelShowChat.Controls.Remove(pnlLoading); pnlLoading.Dispose(); }
                AddChatMessage("Lỗi kết nối: " + ex.Message, isUser: false);
            }
        }


        private Panel CreateLoadingPanel()
        {
            Panel pnlLoading = new Panel();
            pnlLoading.Width = panelShowChat.ClientSize.Width - 25;
            pnlLoading.Height = 55;
            pnlLoading.BackColor = Color.Transparent;

            PictureBox pic = new PictureBox();
            string imagePath = Path.Combine(Application.StartupPath, Setting.url_ChatLoading_image);

            if (File.Exists(imagePath))
            {
                pic.Image = Image.FromFile(imagePath);
                pic.SizeMode = PictureBoxSizeMode.Zoom;
                pic.Size = new Size(100, 50);
                pic.Dock = DockStyle.Left;
                pnlLoading.Controls.Add(pic);
            }
            return pnlLoading;
        }

        private void AddChatMessage(string message, bool isUser)
        {
            // 1. Panel bao ngoài (Wrapper)
            Panel pnlItem = new Panel();
            pnlItem.Width = panelShowChat.ClientSize.Width - 25;
            pnlItem.Padding = new Padding(5);
            pnlItem.BackColor = Color.Transparent;

            // 2. Label nội dung
            Label lbl = new Label();
            BunifuElipse bunifuElipse = new BunifuElipse();
            bunifuElipse.TargetControl = lbl;
            bunifuElipse.ElipseRadius = 30;

            lbl.Text = message;
            lbl.Font = new Font("Microsoft Sans Serif", 12);
            lbl.AutoSize = true;
            lbl.MaximumSize = new Size((int)(pnlItem.Width * 0.7), 0); // Max width 70%

            // 3. Style theo User hoặc AI
            if (isUser)
            {
                lbl.Dock = DockStyle.Right;
                lbl.BackColor = Color.FromArgb(2, 62, 138); // Màu xanh đậm
                lbl.ForeColor = Color.White;
                lbl.TextAlign = ContentAlignment.MiddleRight;
            }
            else
            {
                //lbl.Dock = DockStyle.Left;
                lbl.BackColor = Color.WhiteSmoke; // Màu xám nhạt
                lbl.ForeColor = Color.Black;
                lbl.TextAlign = ContentAlignment.MiddleLeft;

                // --- THÊM NÚT LOA CHO AI ---
                BunifuImageButton btnSpeak = new BunifuImageButton();
                btnSpeak.Image = Image.FromFile(Setting.url_Speaker_image);
                btnSpeak.Size = new Size(25, 25);
                btnSpeak.Cursor = Cursors.Hand;
                btnSpeak.BackColor = Color.Transparent;
                btnSpeak.ImageActive = null;
                btnSpeak.Zoom = 10;

                // Vị trí cố định cho nút loa (Bên trái cùng)
                btnSpeak.Location = new Point(10, 5);

                // Vị trí Label: Nằm sau nút loa 
                lbl.Location = new Point(btnSpeak.Right + 17, 5);
                pnlItem.Controls.Add(btnSpeak);
                pnlItem.Controls.Add(lbl);
                // Sự kiện Click
                btnSpeak.Click += async (s, e) => {
                    btnSpeak.Enabled = false;
                    await PlayTtsAsync(message);
                    btnSpeak.Enabled = true;
                };
            }

            lbl.Padding = new Padding(10);

            // 4. Tính toán chiều cao Panel
            pnlItem.Controls.Add(lbl);
            pnlItem.Height = lbl.PreferredHeight + 15; // + padding

            // 5. Thêm vào giao diện
            panelShowChat.Controls.Add(pnlItem);
            panelShowChat.ScrollControlIntoView(pnlItem);
        }

        // Xử lý phím Enter trong ô chat
        private void txtChatBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Tắt tiếng bíp
                btnSend_Click(sender, e);
            }
        }

        // ######################################################################
        // PHẦN 4: UI EFFECT (SHADOWS)
        // ######################################################################

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Ultility.DrawShadow(e.Graphics, panelSpecialEvent, radius: 20, blurSize: 20);
            Ultility.DrawShadow(e.Graphics, panelUpcomEvent, radius: 10, blurSize: 25);
            Ultility.DrawShadow(e.Graphics, panelCalendarSync, radius: 10, blurSize: 25);
            Ultility.DrawShadow(e.Graphics, panelTimetableUpdate, radius: 10, blurSize: 25);
            Ultility.DrawShadow(e.Graphics, panelChart, radius: 10, blurSize: 25);
            Ultility.DrawShadow(e.Graphics, panelAskAI, radius: 5, blurSize: 50);
        }

        private void btnAddTodo_Click_1(object sender, EventArgs e)
        {
            AddToDoItem("", false, true, null);
        }

        private void picChoosenImage_Click(object sender, EventArgs e)
        {
            Ultility.ChooseImage(picChoosenImage);
            BunifuElipse bunifuElipse = new BunifuElipse();
            bunifuElipse.TargetControl = picChoosenImage;
            bunifuElipse.ElipseRadius = 20;

            // Cập nhật ảnh vào Database
            var userToUpdate = Handle_DTB.gI().Users.Find(frmLogin.idLogin);
            userToUpdate.ImageCustom = ImageUtils.ImageToByteArray(picChoosenImage.Image);
            Handle_DTB.gI().SaveChanges();
        }


        // ######################################################################
        // PHẦN HIỂN THỊ DỮ LIỆU TỪ API
        // ######################################################################
        private async Task DisplaySchedule(string token)
        {

            if (frmFrame.assistantService == null)
            {
                MessageBox.Show("Lỗi: AssistantService không thể khởi tạo. Vui lòng kiểm tra giá trị Setting.ngrokUrl.", "Lỗi Hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Thiết lập Label mặc định (giả sử bạn có 4 Label để hiển thị)
            // Cần đảm bảo các Label này tồn tại trong Form Designer
            lblSummary.Text = "Đang tải dữ liệu...";
            lblLocation.Text = "";
            lblDateTime.Text = "";
            lblTime.Text = "";

            try
            {
                // Bước 1: Gọi API và tải lịch
                // Tải song song cả 2 loại lịch để tối ưu thời gian
                var hutechTask = frmFrame.assistantService.GetHutechScheduleAsync(token);
                var googleTask = frmFrame.assistantService.GetGoogleScheduleAsync();

                await Task.WhenAll(hutechTask, googleTask);

                allSchedules = await hutechTask;
                allGoogleSchedules = await googleTask;

                if (allSchedules == null || !allSchedules.Any())
                {
                    // Cập nhật Label khi không có lịch
                    lblSummary.Text = "Không tìm thấy lịch học nào.";
                    return;
                }
                DateTime currentDateTime = DateTime.Now;

                // 1. Tìm sự kiện gần nhất (StartTime sớm nhất) tính từ thời điểm hiện tại
                ScheduleEvent closestEvent = allSchedules
                    .Where(s => s.StartTime >= currentDateTime)
                    .OrderBy(s => s.StartTime)
                    .FirstOrDefault();

                if (closestEvent == null)
                {
                    // Cập nhật Label khi tất cả lịch đã qua
                    lblSummary.Text = "Không còn lịch học nào sắp diễn ra.";
                    return;
                }
                string eventName = closestEvent.Summary;

                string eventLocation = closestEvent.Location;

                string datePart = closestEvent.StartTime.ToString("yyyy-MM-dd"); // Format: 2025-12-17

                string timeRange = closestEvent.FormattedTime; // Format: 07:35 - 11:35

                lblSummary.Text = eventName;
                lblLocation.Text = eventLocation;
                lblDateTime.Text = datePart;
                lblTime.Text = timeRange;
            }
            catch (Exception ex)
            {
                lblSummary.Text = "Lỗi khi lấy dữ liệu.";
                lblLocation.Text = $"Chi tiết: {ex.Message}";
                MessageBox.Show($"Lỗi khi lấy lịch học: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ######################################################################
        // Xử lý truyền dữ liệu MonthCalendar 
        // ######################################################################
        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            // 1. Lấy ngày được chọn từ Calendar
            DateTime selectedDate = e.Start.Date;

            // 2. Kiểm tra xem danh sách lịch (allSchedules) đã có dữ liệu chưa
            if (allGoogleSchedules == null)
            {
                MessageBox.Show($"Dữ liệu lịch trình chưa được tải. Vui lòng đợi trong giây lát.",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 3. Lọc danh sách các sự kiện diễn ra trong ngày được chọn
            var eventsInDay = allGoogleSchedules
                .Where(s => s.StartTime.Date == selectedDate)
                .OrderBy(s => s.StartTime)
                .ToList();

            // 4. Xây dựng nội dung thông báo
            string messageTitle = $"Lịch trình ngày {selectedDate:dd/MM/yyyy}";
            string messageContent = "";

            if (eventsInDay.Count > 0)
            {
                messageContent = $"Bạn có {eventsInDay.Count} sự kiện vào ngày này\n\n";
            }
            else
            {
                messageContent = "Không có sự kiện hoặc lịch học nào trong ngày này.";
            }

            // 5. Hiển thị MessageBox cho người dùng
            MessageBox.Show(messageContent, messageTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public void CheckUserInfoStatus()
        {
            try
            {
                var db = Handle_DTB.gI();
                var user = db.Users.Find(frmLogin.idLogin);
                var userSetting = db.UserSettings.Find(frmLogin.idLogin);

                // 1. Xác định các điều kiện thiếu
                bool isEmailMissing = string.IsNullOrWhiteSpace(user?.Email) || user.Email.EndsWith("@simulation.com");
                bool isTokenEmpty = string.IsNullOrEmpty(userSetting?.TokenHutech);

                // 2. Tính toán số lượng thông tin còn thiếu
                int missingCount = 0;
                if (isEmailMissing) missingCount++;
                if (isTokenEmpty) missingCount++;

                if (missingCount > 0)
                {
                    // Trạng thái: Cần cập nhật
                    btnUpdateStatus.Visible = true;
                    btnUpdateStatus.Text = $"{missingCount} Update Info"; // Hiển thị số lượng (VD: 2 Update Info)
                    btnUpdateStatus.FillColor = Color.Violet; // Đổi màu đỏ nhạt để gây chú ý (tùy chọn)

                    // Hiển thị chuông thông báo
                    if (File.Exists(Setting.url_Notice_image))
                    {
                        picNotice.Image = Image.FromFile(Setting.url_Notice_image);
                        picNotice.Visible = true;
                        picNotice.BringToFront();
                    }
                }
                else
                {
                    // Trạng thái: Đã hoàn thành (Thay vì ẩn đi, ta đổi nội dung)
                    btnUpdateStatus.Visible = true;
                    btnUpdateStatus.Text = "All Caught Up! ✨"; // Thông điệp tích cực
                    btnUpdateStatus.FillColor = Color.Fuchsia;

                    // Ẩn chuông thông báo vì không còn gì khẩn cấp
                    picNotice.Visible = false;
                }
            }
            catch { /* Tránh crash khi Database đang bận */ }
        }

        private async void picMicro_Click(object sender, EventArgs e)
        {
            if (!_isRecording)
            {
                try
                {
                    // --- BẮT ĐẦU THU ÂM ---
                    waveIn = new WaveInEvent();
                    waveIn.WaveFormat = new WaveFormat(16000, 1);

                    mp3Writer = new LameMP3FileWriter(fullPath, waveIn.WaveFormat, 128);

                    waveIn.DataAvailable += (s, args) =>
                    {
                        mp3Writer.Write(args.Buffer, 0, args.BytesRecorded);
                    };

                    waveIn.StartRecording();
                    _isRecording = true;

                    picMicro.Image = Image.FromFile(Setting.url_Micro_recording_image);
                    txtChatBox.PlaceholderText = "Đang lắng nghe...";
                    txtChatBox.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi Mic: " + ex.Message);
                }
            }
            else
            {
                // --- BƯỚC 1: DỪNG VÀ GIẢI PHÓNG FILE (QUAN TRỌNG NHẤT) ---
                try
                {
                    if (waveIn != null)
                    {
                        waveIn.StopRecording();
                        waveIn.Dispose();
                        waveIn = null;
                    }

                    if (mp3Writer != null)
                    {
                        mp3Writer.Dispose(); // Lệnh này sẽ flush dữ liệu và đóng file MP3
                        mp3Writer = null;
                    }

                    _isRecording = false;
                    // Trả lại icon micro bình thường (Bạn hãy thay đổi url_Micro_default_image cho đúng biến của bạn)
                    // picMicro.Image = Image.FromFile(Setting.url_Micro_default_image); 

                    // Đợi 1 chút để hệ điều hành giải phóng hoàn toàn handle file
                    await Task.Delay(300);

                    // --- BƯỚC 2: ĐỌC FILE VÀ GỬI API ---
                    if (!File.Exists(fullPath)) return;
                    byte[] binaryData = File.ReadAllBytes(fullPath);

                    txtChatBox.PlaceholderText = "Đang xử lý giọng nói...";
                    string resultText = await frmFrame.assistantService.SpeechToTextAsync(binaryData, "voice_input.mp3");
                    txtChatBox.Text = resultText;

                    // --- BƯỚC 3: XỬ LÝ LOGIC AI (Giữ nguyên logic của bạn) ---
                    if (resultText.Contains("Mực"))
                    {
                        var db = Handle_DTB.gI();
                        User currentUser = db.Users.Find(frmLogin.idLogin);
                        UserSetting userSetting = db.UserSettings.Find(frmLogin.idLogin);

                        string userFullName = currentUser != null ? currentUser.FullName : "Bạn";
                        string userMessageWithContext = $"{userFullName}\n{resultText}";

                        AddChatMessage(userMessageWithContext, isUser: true);
                        txtChatBox.Clear();

                        Panel pnlLoading = CreateLoadingPanel();
                        panelShowChat.Controls.Add(pnlLoading);
                        panelShowChat.ScrollControlIntoView(pnlLoading);

                        if (userSetting != null)
                        {
                            try
                            {
                                var response = await frmFrame.assistantService.ChatAsync(userMessageWithContext + $" Nếu bạn cần ngày tháng năm và giờ thì hôm nay là {DateTime.Now}", userSetting.TokenHutech);
                                AddChatMessage(response.response, isUser: false);
                            }
                            catch (Exception ex)
                            {
                                AddChatMessage("Lỗi kết nối AI: " + ex.Message, isUser: false);
                            }
                            finally
                            {
                                if (pnlLoading != null)
                                {
                                    panelShowChat.Controls.Remove(pnlLoading);
                                    pnlLoading.Dispose();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xử lý file âm thanh: " + ex.Message);
                }
                finally
                {
                    txtChatBox.PlaceholderText = "Enter your question";
                    _isRecording = false;
                }
            }
        }
        private async Task DisplayDeadline()
        {
            txtDeadlineSummary.Text = "Đang tải deadline...";
            txtTimeDeadline.Text = "";
            txtRemainTime.Text = "";

            try
            {
                // 2. Gọi hàm lấy Deadline từ Service (hàm GetDeadlinesAsync đã viết ở câu trước)
                var allDeadlines = await frmFrame.assistantService.GetDeadlinesAsync();

                if (allDeadlines == null || !allDeadlines.Any())
                {
                    txtDeadlineSummary.Text = "Không có deadline nào.";
                    return;
                }

                DateTime now = DateTime.Now;

                // 3. Lọc deadline gần nhất (phải lớn hơn thời gian hiện tại)
                //var closestDeadline = allDeadlines
                //    .Where(d => d.StartTime > now)
                //    .OrderBy(d => d.StartTime)
                //    .FirstOrDefault();

                //Mở command để lấy deadline gần nhất
                //code hiện tại lấy deadline đã qua
                var closestDeadline = allDeadlines
                    .Where(d => d.StartTime < now) // Lấy các deadline đã kết thúc
                    .OrderByDescending(d => d.StartTime) // Sắp xếp giảm dần để lấy cái gần nhất với hiện tại nhất
                    .FirstOrDefault();

                if (closestDeadline != null)
                {
                    txtDeadlineSummary.Text = closestDeadline.Summary;
                    txtTimeDeadline.Text = closestDeadline.StartTime.ToString("dd/MM/yyyy HH:mm");

                    // Tính toán thời gian đã trôi qua
                    TimeSpan passed = now - closestDeadline.StartTime;
                    txtRemainTime.Text = $"Đã trôi qua: {passed.Days} ngày {passed.Hours} giờ";
                    txtRemainTime.ForeColor = Color.Red; // Đổi màu đỏ để báo hiệu đã hết hạn
                }
                //if (closestDeadline != null)
                //{
                //    // Gán dữ liệu vào các Control
                //    txtDeadlineSummary.Text = closestDeadline.Summary;
                //    txtTimeDeadline.Text = closestDeadline.StartTime.ToString("dd/MM/yyyy HH:mm");

                //    // 4. Tính toán thời gian còn lại (Remain Time)
                //    TimeSpan remain = closestDeadline.StartTime - now;

                //    if (remain.TotalDays >= 1)
                //    {
                //        txtRemainTime.Text = $"Còn {(int)remain.TotalDays} ngày {remain.Hours} giờ";
                //    }
                //    else if (remain.TotalHours >= 1)
                //    {
                //        txtRemainTime.Text = $"Còn lại {remain.Hours} giờ {remain.Minutes} phút";
                //    }
                //    else
                //    {
                //        txtRemainTime.Text = $"Chỉ còn {remain.Minutes} phút!";
                //    }
                //}
                else
                {
                    txtDeadlineSummary.Text = "Mọi thứ đã hoàn thành!✨";
                }
            }
            catch (Exception ex)
            {
                txtDeadlineSummary.Text = "Lỗi tải dữ liệu deadline.";
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private async void btnSync_Click(object sender, EventArgs e)
        {
            try
            {
                // Hiệu ứng chờ (tùy chọn)
                btnSync.Enabled = false;
                UserSetting userSetting = frmFrame._db.UserSettings.Find(frmLogin.idLogin);
                string token = userSetting?.TokenHutech;

                // 2. Lấy lịch từ Google Calendar về trước (Sử dụng hàm của bạn)
                // Lưu ý: Class ScheduleEventgg của bạn dùng DateTime.Parse(Start) rất an toàn cho định dạng Google
                List<ScheduleEventgg> googleEvents = await frmFrame.assistantService.GetGoogleScheduleAsync();

                // 3. Lấy lịch học từ Hutech (Sử dụng hàm của bạn)
                List<ScheduleEvent> hutechEvents = await frmFrame.assistantService.GetHutechScheduleAsync(token);

                // 4. Logic kiểm tra trùng và đếm số lượng sự kiện mới
                int newEventsCount = 0;
                List<ScheduleEvent> eventsToSync = new List<ScheduleEvent>();

                foreach (var hEvent in hutechEvents)
                {
                    // Kiểm tra trùng: Cùng tên môn (Summary) và cùng giờ bắt đầu (StartTime)
                    // Tôi dùng so sánh chuỗi định dạng "yyyy-MM-dd HH:mm" để đồng nhất
                    bool isDuplicate = googleEvents.Any(g =>
                        g.Summary.Trim().Equals(hEvent.Summary.Trim(), StringComparison.OrdinalIgnoreCase) &&
                        g.StartTime.ToString("yyyy-MM-dd HH:mm") == hEvent.StartTime.ToString("yyyy-MM-dd HH:mm")
                    );

                    if (!isDuplicate)
                    {
                        newEventsCount++;
                        eventsToSync.Add(hEvent);
                    }
                }

                // 5. Hiển thị kết quả kiểm tra
                if (newEventsCount > 0)
                {
                    var result = MessageBox.Show(
                        $"Hệ thống tìm thấy {newEventsCount} lịch học mới từ Hutech.\n" +
                        $"Bạn có muốn đồng bộ ngay vào Google Calendar không?",
                        "Xác nhận đồng bộ",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );
                    if (result == DialogResult.Yes)
                    {
                        int successCount = 0;
                        foreach (var ev in eventsToSync)
                        {
                            string startTimeStr = ev.StartTime.ToString("yyyy-MM-ddTHH:mm");
                            string desc = $"Phòng: {ev.Location}. {ev.Details}";

                            var apiResult = await frmFrame.assistantService.AddEventDirectAsync(ev.Summary, startTimeStr, desc);

                            if (apiResult.Contains("thành công") || apiResult.Contains("Đã thêm"))
                                successCount++;
                        }

                        MessageBox.Show($"Đã đồng bộ thành công {successCount}/{newEventsCount} lịch học!", "Hoàn tất");
                    }
                }
                else
                {
                    MessageBox.Show("Tất cả lịch học hiện tại đã có trên Google Calendar. Không cần đồng bộ thêm.", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi trong quá trình đồng bộ: {ex.Message}", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSync.Enabled = true;
            }
        }
        private async Task PlayTtsAsync(string text)
        {
            try
            {
                // 1. Tạo đường dẫn lưu file tạm
                string tempFolder = Path.Combine(Application.StartupPath, "TempAudio");
                if (!Directory.Exists(tempFolder)) Directory.CreateDirectory(tempFolder);

                string filePath = Path.Combine(tempFolder, $"tts_{Guid.NewGuid()}.mp3");

                // 2. Gọi API TTS từ Service bạn đã viết
                // Lưu ý: frmFrame.assistantService đã được khởi tạo như trong code chat của bạn
                string savedPath = await frmFrame.assistantService.TextToSpeechAsync(text, filePath);

                if (!string.IsNullOrEmpty(savedPath) && File.Exists(savedPath))
                {
                    // 3. Phát âm thanh (Sử dụng WMP hoặc thư viện khác)
                    // Cách đơn giản nhất trong WinForm dùng Windows Media Player Component ẩn:
                    WMPLib.WindowsMediaPlayer wplayer = new WMPLib.WindowsMediaPlayer();
                    wplayer.URL = savedPath;
                    wplayer.controls.play();

                    // Xóa file sau khi phát (tùy chọn: cần đợi phát xong mới xóa được)
                }
                else
                {
                    MessageBox.Show("Không thể tạo âm thanh từ máy chủ.", "Lỗi TTS");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi phát TTS: " + ex.Message);
            }
        }
        private async void pictureBox9_Click(object sender, EventArgs e)
        {
            await PlayTtsAsync("Xin chào, tôi là Quang mắt lòi");
        }

        private void btnSmartSort_Click(object sender, EventArgs e)
        {
            // Tự động điền câu lệnh vào khung Chat
            txtChatBox.Text = "Sắp xếp giúp mình các task hôm nay với";

            // Kích hoạt nút gửi tin nhắn
            btnSend_Click(null, null);
        }
    }
}