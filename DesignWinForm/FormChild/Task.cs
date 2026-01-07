using DesignWinForm.Database;
using DesignWinForm.moduleAI;
using DesignWinformUI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesignWinForm.FormChild
{
    public partial class frmTask : Form
    {
        // Sử dụng Class ScheduleEventgg mới của bạn
        private List<ScheduleEventgg> _allSchedulesData = new List<ScheduleEventgg>();

        public frmTask()
        {
            InitializeComponent();
        }

        private async void frmTask_Load(object sender, EventArgs e)
        {
            DateTime dateToFilter;

            // Xác định ngày cần lọc từ Ultility hoặc mặc định là hôm nay
            if (Ultility.IsDateSelectedFromCalendar)
            {
                dateToFilter = Ultility.SelectedTaskDate;
                Ultility.IsDateSelectedFromCalendar = false;
            }
            else
            {
                dateToFilter = DateTime.Now.Date;
                Ultility.SelectedTaskDate = dateToFilter;
            }

            btnPickStartDate.Value = dateToFilter;

            // Xóa dữ liệu cũ trên bảng
            listTask.Rows.Clear();

            try
            {
                // Lấy User Setting để lấy Token (nếu cần cho Hutech)
                var userSetting = Handle_DTB.gI().UserSettings.Find(frmLogin.idLogin);
                if (userSetting == null) return;

                AssistantService service = frmFrame.assistantService;
                if (service == null) return;

                // TẢI DỮ LIỆU: Sử dụng class ScheduleEventgg mới
                // Đảm bảo hàm GetGoogleScheduleAsync trong AssistantService đã được sửa trả về List<ScheduleEventgg>
                _allSchedulesData = await service.GetGoogleScheduleAsync();

                // HIỂN THỊ: Gọi hàm lọc và đổ dữ liệu
                FilterAndDisplaySchedules(dateToFilter);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lịch học: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterAndDisplaySchedules(DateTime dateToFilter)
        {
            // Xóa dữ liệu cũ trên giao diện
            listTask.Rows.Clear();

            // Kiểm tra dữ liệu bộ nhớ
            if (_allSchedulesData == null || _allSchedulesData.Count == 0)
            {
                return;
            }

            // 1. Lọc lịch theo đúng ngày (so sánh phần Date) và sắp xếp theo giờ
            var filteredSchedules = _allSchedulesData
                .Where(s => s.StartTime.Date == dateToFilter.Date)
                .OrderBy(s => s.StartTime)
                .ToList();

            // 2. Hiển thị dữ liệu lên DataGridView
            foreach (var schedule in filteredSchedules)
            {
                DateTime dtStart = schedule.StartTime;
                DateTime dtEnd = schedule.EndTime;

                string dateStr = dtStart.ToString("dd/MM/yyyy");
                string timeRange = schedule.FormattedTime; // Sử dụng property format bạn đã viết trong Class mới

                // Xác định trạng thái dựa trên thời gian thực tế
                string status = "Đã diễn ra";
                Color statusColor = Color.DarkGray;

                if (dtStart > DateTime.Now)
                {
                    status = "Chưa diễn ra";
                    statusColor = Color.FromArgb(0, 192, 0); // Xanh lá
                }
                else if (DateTime.Now >= dtStart && DateTime.Now <= dtEnd)
                {
                    status = "Đang diễn ra";
                    statusColor = Color.Blue;
                }

                // Add Row vào DataGridView
                int rowIndex = listTask.Rows.Add(
                    schedule.Summary,            // Cột môn học (DESCRIPTION)
                    schedule.Location ?? "Chưa cập nhật",  // Cột phòng (LOCATION)
                    timeRange,                   // Cột giờ (START - END)
                    dateStr,                     // Cột ngày (DATE)
                    status                       // Cột ghi chú (NOTE)
                );

                // Lưu object vào Tag để lấy dữ liệu nhanh khi cần
                listTask.Rows[rowIndex].Tag = schedule;

                // Định dạng màu sắc cho cột trạng thái (Giả sử tên cột trong Designer là "NOTE")
                if (listTask.Columns.Contains("NOTE"))
                {
                    listTask.Rows[rowIndex].Cells["NOTE"].Style.ForeColor = statusColor;
                    listTask.Rows[rowIndex].Cells["NOTE"].Style.Font = new Font(listTask.Font.FontFamily, 12, FontStyle.Bold);
                }
            }

            // 3. Thông báo kết quả nếu không thấy lịch
            if (filteredSchedules.Count == 0)
            {
                // Chỉ hiện thông báo nếu đây là thao tác của người dùng (không phải load ngầm)
                MessageBox.Show($"Không tìm thấy lịch trình cho ngày {dateToFilter:dd/MM/yyyy}.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void listTask_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Lấy trực tiếp đối tượng từ Tag (đã lưu ở hàm Filter)
            if (listTask.Rows[e.RowIndex].Tag is ScheduleEventgg schedule)
            {
                string message = $"Chi Tiết Lịch Trình:\n\n" +
                                 $"Sự kiện: {schedule.Summary}\n" +
                                 $"Địa điểm: {schedule.Location ?? "N/A"}\n" +
                                 $"Thời gian: {schedule.FormattedTime}\n" +
                                 $"Ngày: {schedule.StartTime:dd/MM/yyyy}\n" +
                                 $"Loại: {schedule.Type}";

                MessageBox.Show(message, "Thông Tin Chi Tiết", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnPickStartDate_onValueChanged(object sender, EventArgs e)
        {
            // Cập nhật lại lịch khi người dùng đổi ngày trên DateTimePicker
            FilterAndDisplaySchedules(btnPickStartDate.Value.Date);
        }

        private void btnAddEvent_Click(object sender, EventArgs e)
        {
            frmAddEvent addEventForm = new frmAddEvent();
            if (addEventForm.ShowDialog() == DialogResult.OK)
            {
                // Sau khi thêm, có thể gọi lại Load để làm mới dữ liệu
                frmTask_Load(null, null);
            }
        }

        #region Các hiệu ứng UI (MouseEnter, Leave, Selection) - Giữ nguyên logic của bạn
        private void listTask_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = listTask.Rows[e.RowIndex];
                if (row.Tag == null || !(row.Tag is ScheduleEventgg)) // Kiểm tra tránh đè lên object dữ liệu
                {
                    // Tạm thời dùng thuộc tính khác để lưu màu cũ nếu cần, 
                    // hoặc chỉ đơn giản là đổi màu highlight
                }
                row.DefaultCellStyle.BackColor = Color.FromArgb(40, 60, 80);
                row.DefaultCellStyle.ForeColor = Color.White;
            }
        }

        private void listTask_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = listTask.Rows[e.RowIndex];
                int rowIndex = row.Index;
                row.DefaultCellStyle.BackColor = (rowIndex % 2 == 0) ? listTask.DefaultCellStyle.BackColor : listTask.AlternatingRowsDefaultCellStyle.BackColor;
                row.DefaultCellStyle.ForeColor = Color.Black;
            }
        }

        private void listTask_SelectionChanged(object sender, EventArgs e)
        {
            // Giữ logic mặc định của DataGridView khi chọn dòng
        }
        #endregion
    }
}