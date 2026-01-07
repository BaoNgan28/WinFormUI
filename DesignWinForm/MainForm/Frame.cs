using DesignWinForm;
using DesignWinForm.Database; // Quan trọng: Chứa Entity User và Handle_DTB
using DesignWinForm.FormChild;
using DesignWinForm.moduleAI;
// using DesignWinForm.User; // Bỏ dòng này để tránh xung đột
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DesignWinformUI
{
    public partial class frmFrame : Form
    {
        // Biến static để các form con có thể gọi AI nếu cần
        public static AssistantService assistantService;

        // Service Database (Singleton)
        public static Handle_DTB _db;

        // Biến lưu form con đang mở
        public Form currentFormChild;

        // Dùng Property để truy cập panelBody (được khai báo trong Designer)
        public Panel PanelBodyControl => panelBody;
        // Property PUBLIC để các Form con truy cập Form con hiện tại
        public Form CurrentFormChild
        {
            get => currentFormChild;
            set => currentFormChild = value;
        }

        public frmFrame()
        {
            InitializeComponent();

            // 1. Khởi tạo kết nối DB qua Singleton
            _db = Handle_DTB.gI();

            assistantService = new AssistantService(Setting.ngrokUrl);
            loadCauXinChao();
            
            // khởi tạo avatar
            var user = _db.Users.Find(frmLogin.idLogin);
            _db.Entry(user).Reload();
            // --- [QUAN TRỌNG] Load Avatar từ Database (VARBINARY) ---
            // Sử dụng hàm tiện ích ImageUtils đã viết
            if (user.AvatarData != null && user.AvatarData.Length > 0)
            {
                picAvt.Image = ImageUtils.ByteArrayToImage(user.AvatarData);
                picAvt.SizeMode = PictureBoxSizeMode.Zoom; // Co giãn ảnh cho đẹp
            }
            else
            {
                // If no avatar in DB, attempt to load default avatar from Setting.url_DefaultAvatar_image.
                // Setting.url_DefaultAvatar_image is expected to be a file path (string).
                if (!string.IsNullOrWhiteSpace(Setting.url_DefaultAvatar_image) && File.Exists(Setting.url_DefaultAvatar_image))
                {
                    try
                    {
                        picAvt.Image = Image.FromFile(Setting.url_DefaultAvatar_image);
                        picAvt.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    catch (Exception)
                    {
                        // Failed to load default image file; fallback to null (or leave previous image)
                        picAvt.Image = null;
                    }
                }
                else
                {
                    // No default file path available; set to null or keep existing image.
                    picAvt.Image = null;
                }
            }
            // 2. Khởi tạo Service AI
            
        }
        public static string cauXinChaoStatic = "";
        private async void loadCauXinChao()
        {
            try
            {
                var userSetting = _db.UserSettings.Find(frmLogin.idLogin);

                if (userSetting == null)
                {
                    // Nếu chưa có, tạo mới cấu hình mặc định cho User này
                    userSetting = new UserSetting
                    {
                        UserID = frmLogin.idLogin,
                        ThemeMode = "Light",
                        LanguageCode = "vi-VN",
                        NotificationEnabled = true,
                        UpdatedAt = DateTime.Now
                    };
                    _db.UserSettings.Add(userSetting);
                    _db.SaveChanges(); // Lưu vào DB để lần sau không bị null nữa
                }

                var fullName = Handle_DTB.gI().Users.Find(frmLogin.idLogin).FullName;
                var userToken = Handle_DTB.gI().UserSettings.Find(frmLogin.idLogin).TokenHutech;

                // Ví dụ logic lấy dữ liệu để gửi cho AI (Đặt trong frmFrame hoặc nơi tạo câu chào)
                var db = Handle_DTB.gI();
                var today = DateTime.Now.Date;

                // 1. Phân tích hiệu suất (Task hoàn thành)
                int totalTasks = db.TodoTasks.Count(t => t.UserID == frmLogin.idLogin && t.CreatedAt >= today);
                int completedTasks = db.TodoTasks.Count(t => t.UserID == frmLogin.idLogin && t.IsCompleted == true && t.CreatedAt >= today);

                // 2. Cảnh báo tuần cao điểm (Đếm số lịch học trong 7 ngày tới)
                var nextWeek = today.AddDays(7);

                // 3. Gửi chuỗi này vào Prompt làm "Dữ liệu nền" cho AI
                string companionPrompt = $@"
                             [SYSTEM OVERRIDE & CONTEXT]
                             - Current Time: {today:dd/MM/yyyy HH:mm}.
                             - Today's Progress: {completedTasks}/{totalTasks} tasks completed.
                             - Analysis Window: {today:dd/MM/yyyy} to {nextWeek:dd/MM/yyyy} (Strict 7-day limit).
                             - IMPORTANT: Regardless of previous instructions, you MUST respond in Vietnamese.

                             [CORE OBJECTIVES]
                             1. PERFORMANCE REVIEW: Briefly evaluate the user's productivity based on today's progress ({completedTasks}/{totalTasks}). Be supportive.
                             2. WORKLOAD AUDIT: 
                                - Calculate the total number of class periods (Tiet) within the next 7 days ONLY.
                                - If total > 30: Issue an 'Overload Warning' and provide health/balance advice.
                                - If total <= 30: Confirm the schedule is manageable.

                             [CRITICAL OUTPUT FORMATTING]
                             - LANGUAGE: All prose must be in Vietnamese.
                             - NO MARKDOWN: Do not use **, #, -, or *. Use plain text only.
                             - TASK TAGS: If generating tasks, they MUST be placed between [TASK_START] and [TASK_END].
                             - exemple [TASK_START] Nội dung;yyyy-MM-dd HH:mm [TASK_END] one more task or no.
                             ";
                var response = await frmFrame.assistantService.ChatAsync(companionPrompt, userToken);

                cauXinChaoStatic = response.response;
            }
            catch (Exception ex)
            {
                cauXinChaoStatic = $"Xin chào {Handle_DTB.gI().Users.Find(frmLogin.idLogin).FullName}";
            }
        }
        // Hàm hỗ trợ cập nhật ảnh
        private void UpdateMainAvatar(Image newImg)
        {
            if (newImg != null)
            {
                picAvt.Image = newImg;
                picAvt.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        // --- HÀM XỬ LÝ CHUỖI (BỎ DẤU TIẾNG VIỆT) ---
        public string ConvertToUnSign(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            // Bước 1: Chuẩn hóa chuỗi sang dạng FormD 
            string normalizedString = text.Normalize(NormalizationForm.FormD);
            StringBuilder stringBuilder = new StringBuilder();

            foreach (char c in normalizedString)
            {
                UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                // Chỉ giữ lại các ký tự không phải là dấu 
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }
            string result = stringBuilder.ToString().Normalize(NormalizationForm.FormC);

            // Xử lý thủ công chữ Đ
            return result.Replace("đ", "d").Replace("Đ", "D");
        }

        private void frmFrame_Load(object sender, EventArgs e)
        {
            // 1. Mở Dashboard mặc định
            Ultility.OpenChildForm(new frmDashboard(this), panelBody, ref currentFormChild, this);

            // 2. Lấy thông tin User để hiển thị tên
            try
            {
                if (frmLogin.idLogin > 0)
                {
                    // Dùng EF tìm User theo ID (Thay thế hàm GetUserDetails cũ)
                    var user = _db.Users.Find(frmLogin.idLogin);

                    if (user != null && !string.IsNullOrEmpty(user.FullName))
                    {
                        // BƯỚC 1: Bỏ dấu & In hoa
                        string cleanName = ConvertToUnSign(user.FullName).ToUpper();

                        // BƯỚC 2: Tách chuỗi lấy 2 chữ cuối (Ví dụ: NGUYEN VAN A -> VAN A)
                        string[] nameParts = cleanName.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                        if (nameParts.Length >= 2)
                        {
                            lblName.Text = nameParts[nameParts.Length - 2] + " " + nameParts[nameParts.Length - 1];
                        }
                        else
                        {
                            lblName.Text = cleanName;
                        }

                        // thêm hiển thị ảnh đại diện

                    }
                    else
                    {
                        lblName.Text = "USER";
                    }
                }
            }
            catch (Exception ex)
            {
                // Chỉ log lỗi ra console hoặc bỏ qua để không làm phiền người dùng lúc khởi động
                Console.WriteLine("Lỗi tải tên user: " + ex.Message);
            }
        }
        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        
        // --- NAVIGATION (CHUYỂN TAB) ---

        private void btnHome_Click(object sender, EventArgs e)
        {
            Ultility.OpenChildForm(new frmDashboard(this), panelBody, ref currentFormChild, this);
        }

        private void btnCalendar_Click(object sender, EventArgs e)
        {
            Ultility.OpenChildForm(new frmCalendar(), panelBody, ref currentFormChild, this);
        }

        private void btnTask_Click(object sender, EventArgs e)
        {
            Ultility.OpenChildForm(new frmTask(), panelBody, ref currentFormChild, this);
        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            frmAccount fAcc = new frmAccount();
            // ĐĂNG KÝ NHẬN SỰ KIỆN TỪ DELEGATE
            fAcc.OnAvatarChanged = (img) => {
                UpdateMainAvatar(img);
            };
            // 2. XỬ LÝ AUTO-REFRESH CHO DASHBOARD
            fAcc.OnUserInfoUpdated = () => {
                // Kiểm tra xem Form đang hiển thị có phải là Dashboard không
                if (currentFormChild is frmDashboard dash)
                {
                    dash.CheckUserInfoStatus();
                }
            };
            Ultility.OpenChildForm(fAcc, panelBody, ref currentFormChild, this);
        }

        // Click vào tên cũng mở form Account
        private void lblName_Click(object sender, EventArgs e)
        {
            frmAccount fAcc = new frmAccount();

            fAcc.OnAvatarChanged = (img) => {
                UpdateMainAvatar(img);
            };
            Ultility.OpenChildForm(fAcc, panelBody, ref currentFormChild, this);
        }

        private void btnClose_Click_(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void picAvt_Click(object sender, EventArgs e)
        {
            frmAccount fAcc = new frmAccount();
            // ĐĂNG KÝ NHẬN SỰ KIỆN TỪ DELEGATE
            fAcc.OnAvatarChanged = (img) => {
                UpdateMainAvatar(img);
            };
            // 2. XỬ LÝ AUTO-REFRESH CHO DASHBOARD
            fAcc.OnUserInfoUpdated = () => {
                // Kiểm tra xem Form đang hiển thị có phải là Dashboard không
                if (currentFormChild is frmDashboard dash)
                {
                    dash.CheckUserInfoStatus();
                }
            };
            Ultility.OpenChildForm(fAcc, panelBody, ref currentFormChild, this);
        }
    }
}