namespace DesignWinForm.FormChild
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panelUsername = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelPassword = new System.Windows.Forms.Panel();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSeenPass = new ns1.BunifuImageButton();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.ElipsePanelUser = new ns1.BunifuElipse(this.components);
            this.ElipsePassword = new ns1.BunifuElipse(this.components);
            this.ElipsebtnLogin = new ns1.BunifuElipse(this.components);
            this.btnlogin = new ns1.BunifuFlatButton();
            this.ElipseloginGG = new ns1.BunifuElipse(this.components);
            this.btn_loginGG = new ns1.BunifuFlatButton();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.panelUsername.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelPassword.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnSeenPass)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.BackColor = System.Drawing.Color.Transparent;
            this.lblUsername.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsername.ForeColor = System.Drawing.Color.Black;
            this.lblUsername.Location = new System.Drawing.Point(45, 235);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(124, 27);
            this.lblUsername.TabIndex = 6;
            this.lblUsername.Text = "Username";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblPassword.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ForeColor = System.Drawing.Color.Black;
            this.lblPassword.Location = new System.Drawing.Point(47, 368);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(122, 27);
            this.lblPassword.TabIndex = 7;
            this.lblPassword.Text = "Password";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Arial", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(39, 119);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(473, 53);
            this.label1.TabIndex = 8;
            this.label1.Text = "Login to your Account";
            // 
            // panelUsername
            // 
            this.panelUsername.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelUsername.Controls.Add(this.txtUsername);
            this.panelUsername.Controls.Add(this.pictureBox1);
            this.panelUsername.Location = new System.Drawing.Point(47, 270);
            this.panelUsername.Name = "panelUsername";
            this.panelUsername.Size = new System.Drawing.Size(509, 77);
            this.panelUsername.TabIndex = 9;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(11, 19);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(30, 38);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panelPassword
            // 
            this.panelPassword.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelPassword.Controls.Add(this.txtPassword);
            this.panelPassword.Controls.Add(this.btnSeenPass);
            this.panelPassword.Controls.Add(this.pictureBox2);
            this.panelPassword.Location = new System.Drawing.Point(47, 398);
            this.panelPassword.Name = "panelPassword";
            this.panelPassword.Size = new System.Drawing.Size(509, 77);
            this.panelPassword.TabIndex = 10;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtPassword.BorderColor = System.Drawing.Color.Transparent;
            this.txtPassword.BorderThickness = 0;
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.DefaultText = "";
            this.txtPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPassword.DisabledState.Parent = this.txtPassword;
            this.txtPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPassword.FillColor = System.Drawing.Color.WhiteSmoke;
            this.txtPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPassword.FocusedState.Parent = this.txtPassword;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.ForeColor = System.Drawing.Color.Black;
            this.txtPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPassword.HoverState.Parent = this.txtPassword;
            this.txtPassword.Location = new System.Drawing.Point(53, 22);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(7, 8, 7, 8);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '\0';
            this.txtPassword.PlaceholderText = "Enter your password";
            this.txtPassword.SelectedText = "";
            this.txtPassword.ShadowDecoration.Parent = this.txtPassword;
            this.txtPassword.Size = new System.Drawing.Size(412, 36);
            this.txtPassword.TabIndex = 24;
            this.txtPassword.TextOffset = new System.Drawing.Point(0, -3);
            this.txtPassword.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPasswordKeyDown);
            // 
            // btnSeenPass
            // 
            this.btnSeenPass.BackColor = System.Drawing.Color.Transparent;
            this.btnSeenPass.Image = ((System.Drawing.Image)(resources.GetObject("btnSeenPass.Image")));
            this.btnSeenPass.ImageActive = null;
            this.btnSeenPass.Location = new System.Drawing.Point(477, 22);
            this.btnSeenPass.Name = "btnSeenPass";
            this.btnSeenPass.Size = new System.Drawing.Size(25, 38);
            this.btnSeenPass.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnSeenPass.TabIndex = 25;
            this.btnSeenPass.TabStop = false;
            this.btnSeenPass.Zoom = 10;
            this.btnSeenPass.Click += new System.EventHandler(this.btnSeenPass_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(11, 20);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(30, 38);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            // 
            // ElipsePanelUser
            // 
            this.ElipsePanelUser.ElipseRadius = 25;
            this.ElipsePanelUser.TargetControl = this.panelUsername;
            // 
            // ElipsePassword
            // 
            this.ElipsePassword.ElipseRadius = 25;
            this.ElipsePassword.TargetControl = this.panelPassword;
            // 
            // ElipsebtnLogin
            // 
            this.ElipsebtnLogin.ElipseRadius = 25;
            this.ElipsebtnLogin.TargetControl = this.btnlogin;
            // 
            // btnlogin
            // 
            this.btnlogin.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(4)))), ((int)(((byte)(94)))));
            this.btnlogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(4)))), ((int)(((byte)(94)))));
            this.btnlogin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnlogin.BorderRadius = 0;
            this.btnlogin.ButtonText = "Sign in";
            this.btnlogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnlogin.DisabledColor = System.Drawing.Color.Gray;
            this.btnlogin.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogin.Iconcolor = System.Drawing.Color.Transparent;
            this.btnlogin.Iconimage = null;
            this.btnlogin.Iconimage_right = null;
            this.btnlogin.Iconimage_right_Selected = null;
            this.btnlogin.Iconimage_Selected = null;
            this.btnlogin.IconMarginLeft = 0;
            this.btnlogin.IconMarginRight = 0;
            this.btnlogin.IconRightVisible = true;
            this.btnlogin.IconRightZoom = 0D;
            this.btnlogin.IconVisible = false;
            this.btnlogin.IconZoom = 90D;
            this.btnlogin.IsTab = false;
            this.btnlogin.Location = new System.Drawing.Point(47, 504);
            this.btnlogin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnlogin.Name = "btnlogin";
            this.btnlogin.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(4)))), ((int)(((byte)(94)))));
            this.btnlogin.OnHovercolor = System.Drawing.Color.SteelBlue;
            this.btnlogin.OnHoverTextColor = System.Drawing.Color.White;
            this.btnlogin.selected = false;
            this.btnlogin.Size = new System.Drawing.Size(509, 77);
            this.btnlogin.TabIndex = 17;
            this.btnlogin.Text = "Sign in";
            this.btnlogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnlogin.Textcolor = System.Drawing.Color.White;
            this.btnlogin.TextFont = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogin.Click += new System.EventHandler(this.btn_login_Click);
            // 
            // ElipseloginGG
            // 
            this.ElipseloginGG.ElipseRadius = 20;
            this.ElipseloginGG.TargetControl = this.btn_loginGG;
            // 
            // btn_loginGG
            // 
            this.btn_loginGG.Activecolor = System.Drawing.Color.WhiteSmoke;
            this.btn_loginGG.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btn_loginGG.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_loginGG.BorderRadius = 0;
            this.btn_loginGG.ButtonText = "         Continue with Google";
            this.btn_loginGG.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_loginGG.DisabledColor = System.Drawing.Color.Gray;
            this.btn_loginGG.ForeColor = System.Drawing.Color.Black;
            this.btn_loginGG.Iconcolor = System.Drawing.Color.Transparent;
            this.btn_loginGG.Iconimage = null;
            this.btn_loginGG.Iconimage_right = null;
            this.btn_loginGG.Iconimage_right_Selected = null;
            this.btn_loginGG.Iconimage_Selected = null;
            this.btn_loginGG.IconMarginLeft = 0;
            this.btn_loginGG.IconMarginRight = 0;
            this.btn_loginGG.IconRightVisible = true;
            this.btn_loginGG.IconRightZoom = 0D;
            this.btn_loginGG.IconVisible = false;
            this.btn_loginGG.IconZoom = 90D;
            this.btn_loginGG.IsTab = false;
            this.btn_loginGG.Location = new System.Drawing.Point(47, 612);
            this.btn_loginGG.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_loginGG.Name = "btn_loginGG";
            this.btn_loginGG.Normalcolor = System.Drawing.Color.WhiteSmoke;
            this.btn_loginGG.OnHovercolor = System.Drawing.Color.WhiteSmoke;
            this.btn_loginGG.OnHoverTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(62)))), ((int)(((byte)(138)))));
            this.btn_loginGG.selected = false;
            this.btn_loginGG.Size = new System.Drawing.Size(509, 39);
            this.btn_loginGG.TabIndex = 21;
            this.btn_loginGG.Text = "         Continue with Google";
            this.btn_loginGG.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btn_loginGG.Textcolor = System.Drawing.Color.Black;
            this.btn_loginGG.TextFont = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_loginGG.Click += new System.EventHandler(this.bunifuFlatButton1_Click_1);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkGray;
            this.label3.Location = new System.Drawing.Point(48, 183);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(244, 24);
            this.label3.TabIndex = 20;
            this.label3.Text = "Please enter your details";
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(190, 616);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(44, 30);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 0;
            this.pictureBox4.TabStop = false;
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtUsername.BorderColor = System.Drawing.Color.Transparent;
            this.txtUsername.BorderThickness = 0;
            this.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUsername.DefaultText = "";
            this.txtUsername.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtUsername.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtUsername.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUsername.DisabledState.Parent = this.txtUsername;
            this.txtUsername.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUsername.FillColor = System.Drawing.Color.WhiteSmoke;
            this.txtUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUsername.FocusedState.Parent = this.txtUsername;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsername.ForeColor = System.Drawing.Color.Black;
            this.txtUsername.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUsername.HoverState.Parent = this.txtUsername;
            this.txtUsername.Location = new System.Drawing.Point(53, 21);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(7, 8, 7, 8);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PasswordChar = '\0';
            this.txtUsername.PlaceholderText = "Enter your username";
            this.txtUsername.SelectedText = "";
            this.txtUsername.ShadowDecoration.Parent = this.txtUsername;
            this.txtUsername.Size = new System.Drawing.Size(412, 36);
            this.txtUsername.TabIndex = 23;
            this.txtUsername.TextOffset = new System.Drawing.Point(0, -3);
            // 
            // frmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(602, 726);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btn_loginGG);
            this.Controls.Add(this.panelUsername);
            this.Controls.Add(this.btnlogin);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.panelPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmLogin";
            this.Text = "Login";
            this.Load += new System.EventHandler(this.Login_Load);
            this.panelUsername.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelPassword.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnSeenPass)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelPassword;
        private System.Windows.Forms.Panel panelUsername;
        private System.Windows.Forms.PictureBox pictureBox1;
        private ns1.BunifuElipse ElipsePanelUser;
        private System.Windows.Forms.PictureBox pictureBox2;
        private ns1.BunifuElipse ElipsePassword;
        private ns1.BunifuElipse ElipsebtnLogin;
        private ns1.BunifuElipse ElipseloginGG;
        private ns1.BunifuFlatButton btnlogin;
        private System.Windows.Forms.Label label3;
        private ns1.BunifuFlatButton btn_loginGG;
        private System.Windows.Forms.PictureBox pictureBox4;
        private ns1.BunifuImageButton btnSeenPass;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
    }
}