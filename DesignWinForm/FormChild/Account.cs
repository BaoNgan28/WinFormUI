using DesignWinForm.Database; // Chứa User entity, Handle_DTB và ImageUtils
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace DesignWinForm.FormChild
{
    public partial class frmAccount : Form
    {
        //delegate để thông báo thay đổi avatar lên frmFrame
        public Action<Image> OnAvatarChanged;
        //delegate để thông báo cập nhật info
        public Action OnUserInfoUpdated;

        private int _currentUserId;
        // Không tạo mới, chỉ tham chiếu đến Singleton
        private Handle_DTB _db;

        public frmAccount()
        {
            InitializeComponent();

            // 1. Lấy ID người dùng đã đăng nhập từ biến tĩnh bên form Login
            _currentUserId = frmLogin.idLogin;

            // 2. Lấy kết nối Singleton
            _db = Handle_DTB.gI();

            // 3. Gán sự kiện
            this.Load += FrmAccount_Load;

            // Thêm con trỏ chuột dạng bàn tay để người dùng biết có thể click
            picChoose.Cursor = Cursors.Hand;

            //Chỉnh label trong suốt với picturebox
            lblFullNameDisplay.Parent = picBackAccount;
            lblFullNameDisplay.BackColor = Color.Transparent;
            lblFullNameDisplay.Location = new Point(
                (picBackAccount.Width - lblFullNameDisplay.Width) / 2, 331
            );
        }

        private void FrmAccount_Load(object sender, EventArgs e)
        {
            LoadFullInfo();
        }

        private void LoadFullInfo()
        {
            try
            {
                if (_currentUserId <= 0)
                {
                    MessageBox.Show("Không tìm thấy thông tin người dùng (ID không hợp lệ).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 4. Tìm User trong Database bằng EF
                // Reload lại data từ DB để đảm bảo lấy Avatar mới nhất
                var user = _db.Users.Find(_currentUserId);
                var UserSetting = _db.UserSettings.Find(_currentUserId);
                _db.Entry(user).Reload();

                if (user != null)
                {
                    // --- Đổ dữ liệu text ---
                    lblFullNameDisplay.Text = user.FullName;
                    txtUsername.Text = user.Username;
                    txtEmail.Text = user.Email;
                    txtFullName.Text = user.FullName;
                    lblAuthProvider.Text = "Đăng nhập qua: " + (user.AuthProvider ?? "Local");
                    var userSetting = _db.UserSettings.Find(_currentUserId);

                    if (userSetting == null)
                    {
                        userSetting = new UserSetting
                        {
                            UserID = _currentUserId,
                            ThemeMode = "Light",
                            LanguageCode = "vi-VN",
                            NotificationEnabled = true,
                            UpdatedAt = DateTime.Now
                        };
                        _db.UserSettings.Add(userSetting);
                        _db.SaveChanges(); 
                    }

                    txtTokenHutech.Text = userSetting.TokenHutech;
                    // --- Xử lý quyền hạn ---
                    if (user.AuthProvider == "Google")
                    {
                        txtUsername.ReadOnly = true;
                        txtEmail.ReadOnly = true;
                        txtUsername.BackColor = Color.WhiteSmoke;
                        txtEmail.BackColor = Color.WhiteSmoke;
                    }
                    else
                    {
                        txtUsername.ReadOnly = true;
                        txtEmail.ReadOnly = false;
                    }

                    // --- [QUAN TRỌNG] Load Avatar từ Database (VARBINARY) ---
                    // Sử dụng hàm tiện ích ImageUtils đã viết
                    if (user.AvatarData != null && user.AvatarData.Length > 0)
                    {
                        picAvatar.Image = ImageUtils.ByteArrayToImage(user.AvatarData);
                        picAvatar.SizeMode = PictureBoxSizeMode.Zoom; // Co giãn ảnh cho đẹp
                    }
                    else
                    {
                        // If no avatar in DB, attempt to load default avatar from Setting.url_DefaultAvatar_image.
                        // Setting.url_DefaultAvatar_image is expected to be a file path (string).
                        if (!string.IsNullOrWhiteSpace(Setting.url_DefaultAvatar_image) && File.Exists(Setting.url_DefaultAvatar_image))
                        {
                            try
                            {
                                picAvatar.Image = Image.FromFile(Setting.url_DefaultAvatar_image);
                                picAvatar.SizeMode = PictureBoxSizeMode.Zoom;

                            }
                            catch (Exception)
                            {
                                // Failed to load default image file; fallback to null (or leave previous image)
                                picAvatar.Image = null;
                            }
                        }
                        else
                        {
                            // No default file path available; set to null or keep existing image.
                            picAvatar.Image = null;
                        }
                    }

                }
                else
                {
                    MessageBox.Show("Không tìm thấy dữ liệu người dùng trong Database.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện khi click vào ảnh đại diện để đổi ảnh
        private void picChoose_Click(object sender, EventArgs e)
        {
            Ultility.ChooseImage(picAvatar);
        }

        private void BtnSaveChanges_Click(object sender, EventArgs e)
        {
            try
            {
                var userToUpdate = _db.Users.Find(_currentUserId);
                var userSetting = _db.UserSettings.Find(_currentUserId);
                if (userToUpdate != null)
                {
                    // 1. Cập nhật thông tin Text
                    userToUpdate.FullName = txtFullName.Text.Trim();
                    //\
                    DesignWinformUI.frmFrame.CapNhatTenNguoiDung(userToUpdate.FullName);
                    // Kiểm tra Email nếu không phải Google
                    if (userToUpdate.AuthProvider != "Google")
                    {
                        string newEmail = txtEmail.Text.Trim();
                        if (userToUpdate.Email != newEmail)
                        {
                            bool isEmailTaken = _db.Users.Any(u => u.Email == newEmail && u.UserID != _currentUserId);
                            if (isEmailTaken)
                            {
                                MessageBox.Show("Email này đã được sử dụng bởi tài khoản khác!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            userToUpdate.Email = newEmail;
                        }
                    }

                    // 2. [QUAN TRỌNG] Lưu Avatar xuống Database
                    // Lấy ảnh đang hiển thị trên PictureBox, chuyển thành byte[] và lưu
                    if (picAvatar.Image != null)
                    {
                        
                        userToUpdate.AvatarData = ImageUtils.ImageToByteArray(picAvatar.Image);
                        // up avatar mới lên giao diện chính luôn

                        // Kiểm tra xem có Form nào đang lắng nghe (subscribe) sự kiện này không
                        OnAvatarChanged?.Invoke(picAvatar.Image);
                    }
                    else
                    {
                        // Nếu người dùng xóa ảnh (nếu có chức năng đó)
                        // userToUpdate.AvatarData = null; 
                    }

                    if (txtTokenHutech != null)
                    {
                        userSetting.TokenHutech = txtTokenHutech.Text;
                    }
                    // 3. Lưu tất cả thay đổi
                    _db.SaveChanges();
                    // Thông báo cho Dashboard cập nhật lại các nút/chuông thông báo
                    OnUserInfoUpdated?.Invoke();

                    MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 4. Refresh lại giao diện
                    LoadFullInfo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}