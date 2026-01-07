using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesignWinformUI
{
    public partial class frmCalendar : Form
    {
        public frmCalendar()
        {
            InitializeComponent();
        }


        private async void frmCalendar_Load(object sender, EventArgs e)
        {
            await InitializeWebView2();
        }

        private async Task InitializeWebView2()
        {
            // đổi lại như code cũ của m á Quang
            try
            {
                await viewCalendar.EnsureCoreWebView2Async(null);
                viewCalendar.CoreWebView2.Navigate("https://calendar.google.com");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể khởi tạo WebView2: " + ex.Message);
            }
        }

        private void webView21_Click(object sender, EventArgs e)
        {

        }
    }
}