namespace DesignWinForm.Database
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("TodoTasks")]
    public partial class TodoTask
    {
        [Key]
        public int TaskID { get; set; }
        public int UserID { get; set; }

        public int? EstimateMinutes { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; }

        [Required]
        [StringLength(500)]
        public string TaskContent { get; set; }

        public bool? IsCompleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? DueDate { get; set; }      // Hạn chót
        public DateTime? CompletedAt { get; set; }  // Thời gian hoàn thành

        // Khóa ngoại trỏ về User
        public virtual User User { get; set; }
    }
}