using DesignWinForm.Database;
using DesignWinformUI;
using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesignWinForm.FormChild
{
    public partial class frmLogin : Form
    {
        public event EventHandler LoginSuccess;

        public int LoggedInUserId { get; private set; } = 0;
        public static int idLogin;

        public frmLogin()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập hệ thống";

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

        private void Login_Load(object sender, EventArgs e)
        {
            if (txtUsername != null)
                txtUsername.Focus();
            txtPassword.UseSystemPasswordChar = false;
        }

        // ######################################################################
        // PHẦN 1: CÁC HÀM XỬ LÝ LOGIC
        // ######################################################################

        public void ExecuteLoginLocal(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // FIX LỖI Ở ĐÂY: Dùng DesignWinForm.Database.User
                User user = Handle_DTB.gI().Login(username, password);

                if (user != null)
                {
                    OnLoginSuccess(user);
                }
                else
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtUsername.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public async Task ExecuteLoginGoogle()
        {
            try
            {
                ToggleButtons(false);

                GoogleHelper googleHelper = new GoogleHelper();
                var googleUser = await googleHelper.LoginAsync();

                if (googleUser != null)
                {
                    var db = Handle_DTB.gI();

                    // FIX LỖI Ở ĐÂY: Dùng DesignWinForm.Database.User
                    User user = db.Users.FirstOrDefault(u => u.Email == googleUser.Email);

                    if (user == null)
                    {
                        // -- CHƯA CÓ: TẠO MỚI --
                        // FIX LỖI Ở ĐÂY: new DesignWinForm.Database.User
                        user = new DesignWinForm.Database.User
                        {
                            Username = googleUser.Email,
                            Email = googleUser.Email,
                            FullName = googleUser.Name,
                            GoogleID = googleUser.Id,
                            AuthProvider = "Google",
                            IsActive = true,
                            CreatedAt = DateTime.Now,
                            PasswordHash = ""
                        };

                        db.Users.Add(user);
                        db.SaveChanges();
                    }
                    else
                    {
                        if (user.IsActive == false)
                        {
                            MessageBox.Show("Tài khoản này đã bị khóa!", "Thông báo");
                            return;
                        }

                        if (string.IsNullOrEmpty(user.GoogleID))
                        {
                            user.GoogleID = googleUser.Id;
                            user.AuthProvider = "Google";
                            db.SaveChanges();
                        }
                    }

                    OnLoginSuccess(user);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng nhập Google: " + ex.Message, "Lỗi");
            }
            finally
            {
                ToggleButtons(true);
            }
        }

        // FIX LỖI Ở ĐÂY: Tham số truyền vào phải chỉ rõ là Database.User
        private void OnLoginSuccess(DesignWinForm.Database.User user)
        {
            this.LoggedInUserId = user.UserID;
            idLogin = user.UserID;

            MessageBox.Show($"Xin chào {user.FullName ?? user.Username}!", "Đăng nhập thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoginSuccess?.Invoke(this, EventArgs.Empty);
        }

        private void ToggleButtons(bool state)
        {
            if (btn_loginGG != null)
            {
                btn_loginGG.Enabled = state;
                btn_loginGG.Text = state ? "Login with Google" : "   Đang kết nối...";
            }
        }


        // ######################################################################
        // PHẦN 2: CÁC EVENT HANDLER
        // ######################################################################

        private void btn_login_Click(object sender, EventArgs e)
        {
            ExecuteLoginLocal(txtUsername.Text.Trim(), txtPassword.Text.Trim());
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            ExecuteLoginLocal(txtUsername.Text.Trim(), txtPassword.Text.Trim());
        }

        private async void btn_loginGG_Click(object sender, EventArgs e)
        {
            await ExecuteLoginGoogle();
        }

        private async void bunifuFlatButton1_Click(object sender, EventArgs e)
        {
            await ExecuteLoginGoogle();
        }

        private void txtPasswordKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ExecuteLoginLocal(txtUsername.Text.Trim(), txtPassword.Text.Trim());
            }
        }

        private async void pictureBox4_Click(object sender, EventArgs e)
        {
            await ExecuteLoginGoogle();
        }

        private async void bunifuFlatButton1_Click_1(object sender, EventArgs e)
        {
            await ExecuteLoginGoogle();
        }

        private void btnSeenPass_Click(object sender, EventArgs e)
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
    }
}