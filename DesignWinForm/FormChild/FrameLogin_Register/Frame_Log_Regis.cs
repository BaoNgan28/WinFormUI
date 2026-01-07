using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesignWinForm.FormChild.FrameLogin_Register
{
    public partial class frmFrame_Log_Regis : Form
    {
        public frmFrame_Log_Regis()
        {
            InitializeComponent();
            Ultility.OpenChildForm(new frmLogin(), panelLog_Regis, ref currentFormChild, this);
        }
        private Form currentFormChild;

        private readonly Color ActiveColor = Color.FromArgb(2, 62, 138);
        private readonly Color NormalColor = Color.FromArgb(3, 4, 94);

        private void btnLogin_Click(object sender, EventArgs e)
        {
            btnLogin.BackColor = ActiveColor;
            btnRegis.BackColor = NormalColor;

            btnLogin.Normalcolor = ActiveColor;
            btnRegis.Normalcolor = NormalColor;
            Ultility.OpenChildForm(new frmLogin(), panelLog_Regis, ref currentFormChild, this);
        }

        private void btnRegis_Click(object sender, EventArgs e)
        {
            btnRegis.BackColor = ActiveColor;
            btnLogin.BackColor = NormalColor;

            btnRegis.Normalcolor = ActiveColor;
            btnLogin.Normalcolor = NormalColor;
            Ultility.OpenChildForm(new frmRegister(), panelLog_Regis, ref currentFormChild, this);
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
