namespace DesignWinForm.Database
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Users")]
    public partial class User
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public User()
        {
            ChatSessions = new HashSet<ChatSession>();
            UserSettings = new HashSet<UserSetting>();
            TodoTasks = new HashSet<TodoTask>();
        }

        [Key]
        public int UserID { get; set; }

        [StringLength(50)]
        public string Username { get; set; }

        [StringLength(64)]
        public string PasswordHash { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(100)]
        public string GoogleID { get; set; }

        [StringLength(20)]
        public string AuthProvider { get; set; }

        [StringLength(100)]
        public string FullName { get; set; }

        // [MỚI] Thay thế AvatarUrl bằng mảng byte để lưu ảnh trực tiếp (VARBINARY)
        public byte[] AvatarData { get; set; }

        // [MỚI] Thay thế ImageCustom bằng mảng byte để lưu ảnh trực tiếp (VARBINARY)
        public byte[] ImageCustom { get; set; }

        public DateTime? CreatedAt { get; set; }

        public bool? IsActive { get; set; }

        // --- CÁC MỐI QUAN HỆ (NAVIGATION PROPERTIES) ---

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ChatSession> ChatSessions { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<UserSetting> UserSettings { get; set; }

        // [MỚI] Quan hệ 1-Nhiều với bảng TodoTasks
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TodoTask> TodoTasks { get; set; }
    }
}