using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DesignWinForm.Database;

namespace DesignWinForm.FormChild
{
    public partial class frmTaskDetails : Form
    {
        private TodoTask currentTask;
        public frmTaskDetails(TodoTask task)
        {
            InitializeComponent();
            currentTask = task;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmTaskDetails_Load(object sender, EventArgs e)
        {
            // 1. Kiểm tra đối tượng đầu vào để tránh lỗi NullReference
            if (currentTask == null)
            {
                MessageBox.Show("Không tìm thấy dữ liệu công việc!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            // 2. Load thông tin cơ bản
            lblSummary.Text = "Task Description"; // Giữ nguyên label tĩnh hoặc currentTask.Category?.ToUpper();
            txtDescription.Text = currentTask.TaskContent;
            txtCategory.Text = currentTask.Category;

            // 3. Load thông tin thời gian (định dạng dd/MM/yyyy HH:mm)
            txtCreateAt.Text = currentTask.CreatedAt?.ToString("dd/MM/yyyy HH:mm") ?? "Chưa bắt đầu";
            txtDueDate.Text = currentTask.DueDate?.ToString("dd/MM/yyyy HH:mm") ?? "Không có hạn chót";

            // 4. Xử lý tách tổng số phút (EstimateMinutes) ra Hour và Minute
            // Ví dụ: 130 phút -> 2 giờ 10 phút
            int totalMinutes = currentTask.EstimateMinutes ?? 0;

            int hours = totalMinutes / 60;   // Chia lấy phần nguyên
            int minutes = totalMinutes % 60; // Chia lấy phần dư

            txtHour.Text = hours.ToString();
            txtMinute.Text = minutes.ToString();

            // 5. Tùy chỉnh giao diện dựa trên trạng thái hoàn thành (UI Feedback)
            if (currentTask.IsCompleted == true)
            {
                lblTitle.ForeColor = Color.Green;
                btnSave.Enabled = false; // Khóa chỉnh sửa nếu nhiệm vụ đã xong
                btnSave.Text = "Completed";
            }
            else
            {
                lblTitle.ForeColor = Color.FromArgb(2, 62, 138); // Màu xanh đậm ban đầu
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra tính hợp lệ của dữ liệu (Validation)
            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Nội dung công việc không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescription.Focus();
                return;
            }

            try
            {
                // 2. Kết nối Database
                var db = Handle_DTB.gI();

                // 3. Tìm task cần cập nhật trong DB theo ID
                var taskInDb = db.TodoTasks.Find(currentTask.TaskID);

                if (taskInDb != null)
                {
                    // 4. Cập nhật các thông tin cơ bản
                    taskInDb.TaskContent = txtDescription.Text.Trim();
                    taskInDb.Category = txtCategory.Text.Trim();

                    // 5. Xử lý tính toán lại EstimateMinutes từ Hour và Minute
                    // Sử dụng TryParse để tránh lỗi nếu người dùng nhập chữ
                    int.TryParse(txtHour.Text, out int hours);
                    int.TryParse(txtMinute.Text, out int minutes);

                    // Quy đổi về tổng số phút
                    taskInDb.EstimateMinutes = (hours * 60) + minutes;

                    // 6. Xử lý ngày hạn chót (DueDate) 
                    // Nếu bạn cho phép sửa txtDueDate, hãy ép kiểu lại DateTime
                    if (DateTime.TryParseExact(txtDueDate.Text, "dd/MM/yyyy HH:mm", null, System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
                    {
                        taskInDb.DueDate = parsedDate;
                    }

                    // 7. Lưu thay đổi xuống Database
                    db.SaveChanges();

                    // 8. Thông báo và đóng Form
                    MessageBox.Show("Cập nhật nhiệm vụ thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Quan trọng: Trả về DialogResult.OK để Form chính (frmDashboard) biết mà Load lại danh sách
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhiệm vụ này trong hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
