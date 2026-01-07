namespace DesignWinForm.FormChild.FrameLogin_Register
{
    partial class frmFrame_Log_Regis
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFrame_Log_Regis));
            this.ElipseLogin = new ns1.BunifuElipse(this.components);
            this.ElipsebtnLogin = new ns1.BunifuElipse(this.components);
            this.btnLogin = new ns1.BunifuFlatButton();
            this.bunifuGradientPanel3 = new ns1.BunifuGradientPanel();
            this.panelMove = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblNameApp = new System.Windows.Forms.Label();
            this.btnRegis = new ns1.BunifuFlatButton();
            this.picDecor = new System.Windows.Forms.PictureBox();
            this.picMain = new System.Windows.Forms.PictureBox();
            this.panelMove2 = new System.Windows.Forms.Panel();
            this.btnClose = new ns1.BunifuImageButton();
            this.panelLog_Regis = new System.Windows.Forms.Panel();
            this.ElipsebtnRegis = new ns1.BunifuElipse(this.components);
            this.Move = new ns1.BunifuDragControl(this.components);
            this.Move2 = new ns1.BunifuDragControl(this.components);
            this.bunifuGradientPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDecor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMain)).BeginInit();
            this.panelMove2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.SuspendLayout();
            // 
            // ElipseLogin
            // 
            this.ElipseLogin.ElipseRadius = 20;
            this.ElipseLogin.TargetControl = this;
            // 
            // ElipsebtnLogin
            // 
            this.ElipsebtnLogin.ElipseRadius = 25;
            this.ElipsebtnLogin.TargetControl = this.btnLogin;
            // 
            // btnLogin
            // 
            this.btnLogin.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(62)))), ((int)(((byte)(138)))));
            this.btnLogin.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(4)))), ((int)(((byte)(94)))));
            this.btnLogin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLogin.BorderRadius = 0;
            this.btnLogin.ButtonText = "SIGN IN";
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.DisabledColor = System.Drawing.Color.Gray;
            this.btnLogin.Iconcolor = System.Drawing.Color.Transparent;
            this.btnLogin.Iconimage = null;
            this.btnLogin.Iconimage_right = null;
            this.btnLogin.Iconimage_right_Selected = null;
            this.btnLogin.Iconimage_Selected = null;
            this.btnLogin.IconMarginLeft = 0;
            this.btnLogin.IconMarginRight = 0;
            this.btnLogin.IconRightVisible = true;
            this.btnLogin.IconRightZoom = 0D;
            this.btnLogin.IconVisible = true;
            this.btnLogin.IconZoom = 90D;
            this.btnLogin.IsTab = false;
            this.btnLogin.Location = new System.Drawing.Point(79, 447);
            this.btnLogin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(4)))), ((int)(((byte)(94)))));
            this.btnLogin.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(62)))), ((int)(((byte)(138)))));
            this.btnLogin.OnHoverTextColor = System.Drawing.Color.White;
            this.btnLogin.selected = false;
            this.btnLogin.Size = new System.Drawing.Size(441, 90);
            this.btnLogin.TabIndex = 15;
            this.btnLogin.Text = "SIGN IN";
            this.btnLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLogin.Textcolor = System.Drawing.Color.White;
            this.btnLogin.TextFont = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // bunifuGradientPanel3
            // 
            this.bunifuGradientPanel3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuGradientPanel3.BackgroundImage")));
            this.bunifuGradientPanel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bunifuGradientPanel3.Controls.Add(this.panelMove);
            this.bunifuGradientPanel3.Controls.Add(this.label1);
            this.bunifuGradientPanel3.Controls.Add(this.lblNameApp);
            this.bunifuGradientPanel3.Controls.Add(this.btnRegis);
            this.bunifuGradientPanel3.Controls.Add(this.btnLogin);
            this.bunifuGradientPanel3.Controls.Add(this.picDecor);
            this.bunifuGradientPanel3.Controls.Add(this.picMain);
            this.bunifuGradientPanel3.GradientBottomLeft = System.Drawing.Color.Aqua;
            this.bunifuGradientPanel3.GradientBottomRight = System.Drawing.Color.DarkViolet;
            this.bunifuGradientPanel3.GradientTopLeft = System.Drawing.Color.Cyan;
            this.bunifuGradientPanel3.GradientTopRight = System.Drawing.Color.Navy;
            this.bunifuGradientPanel3.Location = new System.Drawing.Point(0, -2);
            this.bunifuGradientPanel3.Name = "bunifuGradientPanel3";
            this.bunifuGradientPanel3.Quality = 10;
            this.bunifuGradientPanel3.Size = new System.Drawing.Size(597, 732);
            this.bunifuGradientPanel3.TabIndex = 19;
            // 
            // panelMove
            // 
            this.panelMove.BackColor = System.Drawing.Color.Transparent;
            this.panelMove.Location = new System.Drawing.Point(0, 3);
            this.panelMove.Name = "panelMove";
            this.panelMove.Size = new System.Drawing.Size(597, 33);
            this.panelMove.TabIndex = 20;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Comic Sans MS", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(4)))), ((int)(((byte)(94)))));
            this.label1.Location = new System.Drawing.Point(157, 295);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(376, 31);
            this.label1.TabIndex = 19;
            this.label1.Text = "Plan your day - Grow your dream";
            // 
            // lblNameApp
            // 
            this.lblNameApp.AutoSize = true;
            this.lblNameApp.BackColor = System.Drawing.Color.Transparent;
            this.lblNameApp.Font = new System.Drawing.Font("Comic Sans MS", 54F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNameApp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(4)))), ((int)(((byte)(94)))));
            this.lblNameApp.Location = new System.Drawing.Point(184, 185);
            this.lblNameApp.Name = "lblNameApp";
            this.lblNameApp.Size = new System.Drawing.Size(350, 125);
            this.lblNameApp.TabIndex = 17;
            this.lblNameApp.Text = "PlanFul";
            // 
            // btnRegis
            // 
            this.btnRegis.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(62)))), ((int)(((byte)(138)))));
            this.btnRegis.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
            this.btnRegis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(4)))), ((int)(((byte)(94)))));
            this.btnRegis.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRegis.BorderRadius = 0;
            this.btnRegis.ButtonText = "SIGN UP";
            this.btnRegis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegis.DisabledColor = System.Drawing.Color.Gray;
            this.btnRegis.Iconcolor = System.Drawing.Color.Transparent;
            this.btnRegis.Iconimage = null;
            this.btnRegis.Iconimage_right = null;
            this.btnRegis.Iconimage_right_Selected = null;
            this.btnRegis.Iconimage_Selected = null;
            this.btnRegis.IconMarginLeft = 0;
            this.btnRegis.IconMarginRight = 0;
            this.btnRegis.IconRightVisible = true;
            this.btnRegis.IconRightZoom = 0D;
            this.btnRegis.IconVisible = true;
            this.btnRegis.IconZoom = 90D;
            this.btnRegis.IsTab = false;
            this.btnRegis.Location = new System.Drawing.Point(79, 564);
            this.btnRegis.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRegis.Name = "btnRegis";
            this.btnRegis.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(4)))), ((int)(((byte)(94)))));
            this.btnRegis.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(62)))), ((int)(((byte)(138)))));
            this.btnRegis.OnHoverTextColor = System.Drawing.Color.White;
            this.btnRegis.selected = false;
            this.btnRegis.Size = new System.Drawing.Size(441, 90);
            this.btnRegis.TabIndex = 16;
            this.btnRegis.Text = "SIGN UP";
            this.btnRegis.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRegis.Textcolor = System.Drawing.Color.White;
            this.btnRegis.TextFont = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegis.Click += new System.EventHandler(this.btnRegis_Click);
            // 
            // picDecor
            // 
            this.picDecor.BackColor = System.Drawing.Color.Transparent;
            this.picDecor.Image = ((System.Drawing.Image)(resources.GetObject("picDecor.Image")));
            this.picDecor.Location = new System.Drawing.Point(501, 627);
            this.picDecor.Name = "picDecor";
            this.picDecor.Size = new System.Drawing.Size(105, 104);
            this.picDecor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDecor.TabIndex = 18;
            this.picDecor.TabStop = false;
            // 
            // picMain
            // 
            this.picMain.BackColor = System.Drawing.Color.Transparent;
            this.picMain.Image = ((System.Drawing.Image)(resources.GetObject("picMain.Image")));
            this.picMain.Location = new System.Drawing.Point(-22, 14);
            this.picMain.Name = "picMain";
            this.picMain.Size = new System.Drawing.Size(318, 347);
            this.picMain.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMain.TabIndex = 14;
            this.picMain.TabStop = false;
            // 
            // panelMove2
            // 
            this.panelMove2.BackColor = System.Drawing.Color.Transparent;
            this.panelMove2.Controls.Add(this.btnClose);
            this.panelMove2.Location = new System.Drawing.Point(597, 1);
            this.panelMove2.Name = "panelMove2";
            this.panelMove2.Size = new System.Drawing.Size(602, 33);
            this.panelMove2.TabIndex = 21;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageActive = null;
            this.btnClose.Location = new System.Drawing.Point(540, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(60, 30);
            this.btnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnClose.TabIndex = 5;
            this.btnClose.TabStop = false;
            this.btnClose.Zoom = 10;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panelLog_Regis
            // 
            this.panelLog_Regis.BackColor = System.Drawing.Color.Transparent;
            this.panelLog_Regis.Location = new System.Drawing.Point(597, 3);
            this.panelLog_Regis.Name = "panelLog_Regis";
            this.panelLog_Regis.Size = new System.Drawing.Size(602, 726);
            this.panelLog_Regis.TabIndex = 20;
            // 
            // ElipsebtnRegis
            // 
            this.ElipsebtnRegis.ElipseRadius = 25;
            this.ElipsebtnRegis.TargetControl = this.btnRegis;
            // 
            // Move
            // 
            this.Move.Fixed = true;
            this.Move.Horizontal = true;
            this.Move.TargetControl = this.panelMove;
            this.Move.Vertical = true;
            // 
            // Move2
            // 
            this.Move2.Fixed = true;
            this.Move2.Horizontal = true;
            this.Move2.TargetControl = this.panelMove2;
            this.Move2.Vertical = true;
            // 
            // frmFrame_Log_Regis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1200, 727);
            this.Controls.Add(this.panelMove2);
            this.Controls.Add(this.panelLog_Regis);
            this.Controls.Add(this.bunifuGradientPanel3);
            this.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmFrame_Log_Regis";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.bunifuGradientPanel3.ResumeLayout(false);
            this.bunifuGradientPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDecor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMain)).EndInit();
            this.panelMove2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private ns1.BunifuElipse ElipseLogin;
        private ns1.BunifuElipse ElipsebtnLogin;
        private ns1.BunifuGradientPanel bunifuGradientPanel3;
        private System.Windows.Forms.Panel panelLog_Regis;
        private System.Windows.Forms.PictureBox picMain;
        private ns1.BunifuFlatButton btnLogin;
        private ns1.BunifuElipse ElipsebtnRegis;
        private ns1.BunifuFlatButton btnRegis;
        private System.Windows.Forms.PictureBox picDecor;
        private System.Windows.Forms.Label lblNameApp;
        private System.Windows.Forms.Label label1;
        private ns1.BunifuImageButton btnClose;
        private System.Windows.Forms.Panel panelMove;
        private ns1.BunifuDragControl Move;
        private System.Windows.Forms.Panel panelMove2;
        private ns1.BunifuDragControl Move2;
    }
}