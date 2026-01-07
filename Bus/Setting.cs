namespace DesignWinForm
{
    public static class Setting
    {
        //database
        public static string connStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=ChatAppDB;Integrated Security=True;";

        // --- CẤU HÌNH API calandar ---
        public static string ClientId = "";
        public static string ClientSecret = "";
        public static string CredPathCalandar = "";

        public static string ngrokUrl = "https://3a5ff29f662e.ngrok-free.app";

        //res
        public static string url_ChatLoading_image = @"Res\Chat.gif";
        public static string url_ShowPassword_image = @"Res\ShowPass.png";
        public static string url_HidePassword_image = @"Res\HidePass.png";
        public static string url_DefaultAvatar_image = @"Res\avt_defau.jpg";
        public static string url_Delete_image = @"Res\delete.png";
        public static string url_Notice_image = @"Res\notice.png";
        public static string url_Micro_recording_image = @"Res\micro.png";
        public static string url_Micro_non_record_image = @"Res\micro(non).png";
        public static string url_Micro_load_image = @"Res\load_micro.gif";
        public static string url_Speaker_image = @"Res\volume-up.png";
        public static string url_Speaker_mute_image = @"Res\mute.png";
    }
}
