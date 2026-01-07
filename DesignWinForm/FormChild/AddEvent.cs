using DesignWinForm.moduleAI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesignWinForm.FormChild
{
    public partial class frmAddEvent : Form
    {
        public frmAddEvent()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu từ giao diện
            string summary = txtDescription.Text; // Tiêu đề
            string location = txtLocation.Text;
            string note = txtNote.Text;

            // Giả sử người dùng nhập đúng định dạng hoặc bạn dùng DateTimePicker
            // Backend yêu cầu: YYYY-MM-DDTHH:MM
            // Ở đây tôi ví dụ ghép ngày hiện tại với giờ trong TextBox
            string datePart = DateTime.Now.ToString("yyyy-MM-dd");
            string startTime = $"{datePart}T{txtTimeStart.Text}"; // Ví dụ: 2023-10-20T14:30

            // 2. Gọi logic xử lý AI (hoặc direct)
            // Lưu ý: Bạn cần truyền token nếu cần, ở đây dùng handle_AI đã khởi tạo
            handle_AI ai = new handle_AI("YOUR_HUTECH_TOKEN");

            btnSave.Enabled = false; // Tránh bấm nhiều lần
            string result = await ai.AddEventDirectAsync(summary, startTime, $"Vị trí: {location}. Ghi chú: {note}");

            // 3. Thông báo kết quả
            MessageBox.Show(result, "Thông báo");
            btnSave.Enabled = true;

            if (!result.Contains("Lỗi"))
            {
                this.Close(); // Đóng form nếu thành công
            }
        }
    }
}
