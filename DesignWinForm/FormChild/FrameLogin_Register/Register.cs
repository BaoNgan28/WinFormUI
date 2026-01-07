using DesignWinForm.Database; // Chứa Entity User và Handle_DTB
using DesignWinformUI; // Chứa GoogleHelper
using System;
using System.Drawing;
using System.Linq; // Cần thiết để query LINQ
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesignWinForm.FormChild
{
    public partial class frmRegister : Form
    {
        // Không cần khai báo biến _service riêng lẻ
        // private Handle_DTB _service; 

        // private Form currentForm; // Biến này chưa dùng, tạm để đó

        public frmRegister()
        {
            InitializeComponent();

            // _service = new Handle_DTB(); // BỎ DÒNG NÀY, dùng Singleton

            // Cấu hình nút mắt ẩn/hiện pass

            txtPassword.PasswordChar = '●';
            if (!string.IsNullOrEmpty(DesignWinForm.Setting.url_HidePassword_image))
            {
                try
                {
                    btnSeenPass.Image = Image.FromFile(DesignWinForm.Setting.url_HidePassword_image);
                    btnSeenPass.Tag = DesignWinForm.Setting.url_HidePassword_image;
                    txtPassword.PasswordChar = '●';
                }
                catch { }
            }
        }

        private void Register_Load(object sender, EventArgs e)
        {
            // Focus vào ô nhập tên khi mở form
            if (txtFullname != null) txtFullname.Focus();
        }

        /// <summary>
        /// Hàm xử lý đăng ký tài khoản mới (Mô phỏng email tự động)
        /// </summary>
        public void ExecuteRegister(string fullname, string username, string password)
        {
            // 1. Validate
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(fullname))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ tên, Username và Password!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (txtUsername != null) txtUsername.Focus();
                return;
            }

            try
            {
                // 2. Giả lập email (theo yêu cầu code cũ)
                string autoEmail = $"{username}@simulation.com";

                // 3. Gọi Service Đăng ký qua Singleton
                // SỬA DÒNG 58: Hàm Register trả về string ("Success" hoặc Lỗi), không phải int
                string result = Handle_DTB.gI().Register(username, password, autoEmail, fullname);

                if (result == "Success")
                {
                    MessageBox.Show($"Tài khoản: {username}\nMật khẩu: {password}",
                                    "Đăng ký thành công!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Tùy chọn: Xóa trắng các ô sau khi đăng ký
                    txtUsername.Clear();
                    txtPassword.Clear();
                    txtFullname.Clear();
                }
                else
                {
                    // Hiển thị thông báo lỗi cụ thể từ Service trả về
                    MessageBox.Show("Đăng ký thất bại: " + result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public async Task ExecuteRegisterGoogle()
        {
            try
            {
                ToggleButtons(false);

                GoogleHelper googleHelper = new GoogleHelper();
                var googleUser = await googleHelper.LoginAsync();

                if (googleUser != null)
                {
                    var db = Handle_DTB.gI();

                    // 1. Kiểm tra xem Email đã tồn tại chưa
                    var existingUser = db.Users.FirstOrDefault(u => u.Email == googleUser.Email);

                    if (existingUser != null)
                    {
                        MessageBox.Show("Tài khoản Google này đã tồn tại trong hệ thống! Vui lòng đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        // 2. Tạo User mới
                        var newUser = new DesignWinForm.Database.User
                        {
                            Username = googleUser.Email,
                            Email = googleUser.Email,
                            FullName = googleUser.Name,
                            GoogleID = googleUser.Id,
                            AuthProvider = "Google",
                            IsActive = true,
                            CreatedAt = DateTime.Now,
                            PasswordHash = "" // Không có pass
                        };

                        db.Users.Add(newUser);
                        db.SaveChanges();

                        MessageBox.Show($"Đăng ký Google thành công!\nXin chào {googleUser.Name}", "Thành công");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng ký Google: " + ex.Message);
            }
            finally
            {
                ToggleButtons(true);
            }
        }

        // Hàm phụ trợ UI
        private void ToggleButtons(bool state)
        {
            if (btn_registerwithGG != null)
            {
                btn_registerwithGG.Enabled = state;
                btn_registerwithGG.Text = state ? "Register with Google" : "Đang kết nối...";
            }
        }

        // ######################################################################
        // EVENT HANDLERS
        // ######################################################################

        private async void btn_registerwithGG_Click(object sender, EventArgs e)
        {
            await ExecuteRegisterGoogle();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            ExecuteRegister(txtFullname.Text.Trim(), txtUsername.Text.Trim(), txtPassword.Text.Trim());
        }

        private void btnSeenPass_Click_1(object sender, EventArgs e)
        {
            if (btnSeenPass.Tag == null) return;

            if (btnSeenPass.Tag.ToString() == DesignWinForm.Setting.url_HidePassword_image)
            {
                // TRẠNG THÁI: MUỐN XEM PASS
                btnSeenPass.Image = Image.FromFile(DesignWinForm.Setting.url_ShowPassword_image);
                btnSeenPass.Tag = DesignWinForm.Setting.url_ShowPassword_image;

                // Guna2: Đặt PasswordChar về rỗng để hiện text
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                // TRẠNG THÁI: MUỐN ẨN PASS
                btnSeenPass.Image = Image.FromFile(DesignWinForm.Setting.url_HidePassword_image);
                btnSeenPass.Tag = DesignWinForm.Setting.url_HidePassword_image;

                // Guna2: Đặt ký tự ẩn
                txtPassword.PasswordChar = '●';
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ExecuteRegister(txtFullname.Text.Trim(), txtUsername.Text.Trim(), txtPassword.Text.Trim());
            }
        }
    }
}