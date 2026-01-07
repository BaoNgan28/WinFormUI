using System;
using System.Collections.Generic;
using System.Data.Entity; // Quan trọng: Để dùng .Include
using System.Linq;

namespace DesignWinForm.Database
{
    public partial class Handle_DTB : DbContext
    {
        // Constructor chuẩn
        public Handle_DTB() : base("name=Handle_DTB")
        {
        }

        // =========================================================
        // 1. KHAI BÁO CÁC BẢNG (DBSETS)
        // =========================================================
        public virtual DbSet<ChatMessage> ChatMessages { get; set; }
        public virtual DbSet<ChatSession> ChatSessions { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<UserSetting> UserSettings { get; set; }

        // [MỚI] Bảng TodoTasks
        public virtual DbSet<TodoTask> TodoTasks { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .Property(e => e.PasswordHash)
                .IsFixedLength()
                .IsUnicode(false);

            // [MỚI] Cấu hình bổ sung cho TodoTask nếu cần (ví dụ Cascade Delete)
            // Mặc định Entity Framework đã hiểu dựa trên User.cs và TodoTask.cs
        }

        // =========================================================
        // 2. SINGLETON PATTERN
        // =========================================================
        private static Handle_DTB _instance;

        public static Handle_DTB gI()
        {
            if (_instance == null)
            {
                _instance = new Handle_DTB();
            }
            return _instance;
        }

        // Biến lưu User hiện tại sau khi đăng nhập
        public User CurrentUser { get; private set; }

        // =========================================================
        // 3. QUẢN LÝ ĐĂNG NHẬP / ĐĂNG XUẤT
        // =========================================================

        /// <summary>
        /// Đăng nhập và load dữ liệu cần thiết
        /// </summary>
        public User Login(string username, string password)
        {
            string inputHash = HashUtils.ComputeSha256Hash(password);

            var user = this.Users
                        .Include(u => u.UserSettings)  // Lấy Setting
                        .Include(u => u.ChatSessions)  // Lấy Chat cũ
                                                       // .Include(u => u.TodoTasks) // Có thể bỏ comment nếu muốn lấy luôn Task
                        .FirstOrDefault(u => u.Username == username && u.PasswordHash == inputHash);

            if (user != null)
            {
                if (user.IsActive == false)
                    throw new Exception("Tài khoản này đã bị khóa!");

                this.CurrentUser = user;
                return user;
            }

            return null;
        }

        public void Logout()
        {
            this.CurrentUser = null;
            if (_instance != null)
            {
                _instance.Dispose();
                _instance = null;
            }
        }

        // =========================================================
        // 4. QUẢN LÝ NGƯỜI DÙNG (USER & AVATAR)
        // =========================================================

        public string Register(string username, string password, string email, string fullname)
        {
            try
            {
                if (this.Users.Any(u => u.Username == username)) return "Tên đăng nhập đã tồn tại!";
                if (this.Users.Any(u => u.Email == email)) return "Email đã được sử dụng!";

                var newUser = new User
                {
                    Username = username,
                    PasswordHash = HashUtils.ComputeSha256Hash(password),
                    Email = email,
                    FullName = fullname,
                    CreatedAt = DateTime.Now,
                    IsActive = true,
                    AuthProvider = "Local",
                    AvatarData = null // Mặc định chưa có ảnh
                };

                this.Users.Add(newUser);
                this.SaveChanges();

                // Tạo luôn Setting mặc định cho user mới
                var newSetting = new UserSetting { UserID = newUser.UserID, ThemeMode = "Light" };
                this.UserSettings.Add(newSetting);
                this.SaveChanges();

                return "Success";
            }
            catch (Exception ex)
            {
                return "Lỗi hệ thống: " + ex.Message;
            }
        }

        /// <summary>
        /// Cập nhật Avatar cho User hiện tại
        /// </summary>
        public bool UpdateAvatar(byte[] imageBytes)
        {
            if (CurrentUser == null) return false;
            try
            {
                // Tìm user trong DB để update (đảm bảo đồng bộ)
                var userInDb = this.Users.Find(CurrentUser.UserID);
                if (userInDb != null)
                {
                    userInDb.AvatarData = imageBytes;
                    this.SaveChanges();

                    // Cập nhật luôn biến local
                    CurrentUser.AvatarData = imageBytes;
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        // =========================================================
        // 5. QUẢN LÝ TODO LIST (MỚI)
        // =========================================================

        /// <summary>
        /// Lấy danh sách việc cần làm của User hiện tại
        /// </summary>
        public List<TodoTask> GetMyTasks()
        {
            if (CurrentUser == null) return new List<TodoTask>();

            // Sắp xếp: Chưa xong lên đầu, sau đó đến ngày tạo mới nhất
            return this.TodoTasks
                       .Where(t => t.UserID == CurrentUser.UserID)
                       .OrderBy(t => t.IsCompleted)
                       .ThenByDescending(t => t.CreatedAt)
                       .ToList();
        }

        /// <summary>
        /// Thêm công việc mới
        /// </summary>
        public TodoTask AddTask(string content, DateTime? dueDate)
        {
            if (CurrentUser == null) return null;
            try
            {
                var newTask = new TodoTask
                {
                    UserID = CurrentUser.UserID,
                    TaskContent = content,
                    DueDate = dueDate,
                    IsCompleted = false,
                    CreatedAt = DateTime.Now
                };

                this.TodoTasks.Add(newTask);
                this.SaveChanges();
                return newTask; // Trả về object để UI tự thêm vào list
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Đổi trạng thái Hoàn thành / Chưa hoàn thành
        /// </summary>
        public bool ToggleTaskStatus(int taskId, bool isCompleted)
        {
            try
            {
                var task = this.TodoTasks.Find(taskId);
                if (task != null && task.UserID == CurrentUser.UserID) // Check UserID để bảo mật
                {
                    task.IsCompleted = isCompleted;

                    // Nếu dùng Trigger SQL thì dòng dưới không cần thiết, 
                    // nhưng gán ở đây giúp UI cập nhật ngay mà không cần reload lại từ DB
                    task.CompletedAt = isCompleted ? DateTime.Now : (DateTime?)null;

                    this.SaveChanges();
                    return true;
                }
            }
            catch { }
            return false;
        }

        /// <summary>
        /// Xóa công việc
        /// </summary>
        public bool DeleteTask(int taskId)
        {
            try
            {
                var task = this.TodoTasks.Find(taskId);
                if (task != null && task.UserID == CurrentUser.UserID)
                {
                    this.TodoTasks.Remove(task);
                    this.SaveChanges();
                    return true;
                }
            }
            catch { }
            return false;
        }

        // =========================================================
        // 6. TIỆN ÍCH KHÁC
        // =========================================================
        public UserSetting GetCurrentSetting()
        {
            if (CurrentUser == null) return null;
            // Reload lại từ DB để chắc chắn lấy dữ liệu mới nhất
            var setting = this.UserSettings.FirstOrDefault(s => s.UserID == CurrentUser.UserID);
            return setting;
        }
    }
}