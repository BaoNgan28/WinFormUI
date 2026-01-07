using DesignWinForm.FormChild;
using DesignWinForm.FormChild.FrameLogin_Register;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesignWinformUI
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            if (Environment.OSVersion.Version.Major >= 6)
                SetProcessDPIAware();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. Khởi tạo Form Login
            frmFrame_Log_Regis loginForm = new frmFrame_Log_Regis();
            // 2. Hiện Form Login dưới dạng hộp thoại (Dialog)
            // Code sẽ dừng ở dòng này chờ người dùng thao tác trên Form Login
            // Khi người dùng đăng nhập thành công (code trong frmLogin set DialogResult = OK), dòng này mới chạy tiếp
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                // 3. Nếu Login thành công -> Chạy Form Chính (frmFrame)
                // Lưu ý: Đảm bảo frmFrame là tên Form chính của bạn
                Application.Run(new frmFrame());
            }
            else
            {
                // Nếu người dùng tắt form login hoặc bấm Cancel -> Thoát app
                Application.Exit();
            }
            //Application.Run(new frmAddEvent());
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();
    }
}