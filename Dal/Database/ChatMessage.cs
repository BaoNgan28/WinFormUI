namespace DesignWinForm.Database
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class ChatMessage
    {
        [Key]
        public long MessageID { get; set; }

        public int SessionID { get; set; }

        [Required]
        [StringLength(10)]
        public string SenderRole { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime? Timestamp { get; set; }

        public virtual ChatSession ChatSession { get; set; }
    }
}
