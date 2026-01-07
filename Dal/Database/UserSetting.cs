namespace DesignWinForm.Database
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class UserSetting
    {
        [Key]
        public int SettingID { get; set; }

        public int UserID { get; set; }

        public string TokenHutech { get; set; }
        public string TokenHutechDaotao { get; set; }

        [StringLength(20)]
        public string ThemeMode { get; set; }

        [StringLength(10)]
        public string LanguageCode { get; set; }

        public bool? NotificationEnabled { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public virtual User User { get; set; }
    }
}
