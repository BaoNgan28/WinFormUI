using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DesignWinformUI.Custom
{
    public class CirClePictureBox : PictureBox
    {
        private int _borderRadius = 15;

        public int BorderRadius
        {
            get { return _borderRadius; }
            set
            {
                _borderRadius = value;
                this.Invalidate();
            }
        }

        public CirClePictureBox()
        {
            this.DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            this.Width = this.Height;

            pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias; 
            base.OnPaint(pe);

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(0, 0, this.Width, this.Height);

                this.Region = new Region(path);
                if (this.Image != null)
                {
                    pe.Graphics.DrawImage(this.Image, 0, 0, this.Width, this.Height);
                }
            }
        }
    }
}
