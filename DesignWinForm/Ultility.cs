using DesignWinForm.FormChild;
using DesignWinForm.FormChild.FrameLogin_Register;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesignWinForm
{
    public static class Ultility
    {
        public static DateTime SelectedTaskDate { get; set; } = DateTime.Now.Date;
        // ⭐ Biến cờ (flag) để xác định xem người dùng có nhấp vào MonthCalendar không
        public static bool IsDateSelectedFromCalendar { get; set; } = false;
        public static void DrawShadow(Graphics g, Control ctrl, int radius, int blurSize)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color shadowColor = Color.FromArgb(150, 0, 0, 0);

            // Vùng bóng đổ lan đều 4 phía
            Rectangle shadowRect = new Rectangle(
                ctrl.Left - blurSize / 2,
                ctrl.Top - blurSize / 2,
                ctrl.Width + blurSize,
                ctrl.Height + blurSize
            );

            using (GraphicsPath path = CreateRoundedRectanglePath(shadowRect, radius))
            using (PathGradientBrush brush = new PathGradientBrush(path))
            {
                // Đậm ở giữa – nhạt dần ra ngoài
                brush.CenterColor = shadowColor;
                brush.SurroundColors = new Color[] { Color.Transparent };

                g.FillPath(brush, path);
            }
        }
        // Tạo đường bo góc
        public static GraphicsPath CreateRoundedRectanglePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);

            path.CloseFigure();
            return path;
        }

        //mở form con trong panel
        public static void OpenChildForm(Form childForm, Panel panelBody, ref Form currentFormChild, Form parentForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }

            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelBody.Controls.Add(childForm);
            panelBody.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();

            // Nếu form con là frmLogin, đăng ký event mới và truyền form cha
            if (currentFormChild is frmLogin loginForm)
            {
                loginForm.LoginSuccess += (s, e) => OnLoginSuccess(parentForm, s, e);
            }
        }
        private static void OnLoginSuccess(Form parentForm, object sender, EventArgs e)
        {
            parentForm.DialogResult = DialogResult.OK;
            parentForm.Close();
        }
        //Chọn hình ảnh
        public static void ChooseImage(PictureBox nameControl)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            open.Title = "Chọn ảnh đại diện";

            if (open.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Load ảnh lên PictureBox để người dùng xem trước
                    // Lưu ý: Lúc này chưa lưu vào DB, chỉ khi bấm nút "Lưu thay đổi" mới lưu
                    nameControl.Image = Image.FromFile(open.FileName);
                    nameControl.SizeMode = PictureBoxSizeMode.Zoom;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("File ảnh không hợp lệ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
