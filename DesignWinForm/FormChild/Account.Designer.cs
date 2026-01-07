namespace DesignWinForm.FormChild
{
    partial class frmAccount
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAccount));
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.ElipsePanelUser = new ns1.BunifuElipse(this.components);
            this.panelUser = new System.Windows.Forms.Panel();
            this.lblAuthProvider = new System.Windows.Forms.Label();
            this.lblFullNameDisplay = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.btnSaveChanges = new ns1.BunifuFlatButton();
            this.label5 = new System.Windows.Forms.Label();
            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtFullName = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtTokenHutech = new Guna.UI2.WinForms.Guna2TextBox();
            this.picBackAccount = new Guna.UI2.WinForms.Guna2PictureBox();
            this.picChoose = new DesignWinformUI.Custom.CirClePictureBox();
            this.cirClePictureBox2 = new DesignWinformUI.Custom.CirClePictureBox();
            this.picAvatar = new DesignWinformUI.Custom.CirClePictureBox();
            this.panelUser.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBackAccount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picChoose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cirClePictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).BeginInit();
            this.SuspendLayout();
            // 
            // ElipsePanelUser
            // 
            this.ElipsePanelUser.ElipseRadius = 200;
            this.ElipsePanelUser.TargetControl = this.panelUser;
            // 
            // panelUser
            // 
            this.panelUser.BackColor = System.Drawing.Color.White;
            this.panelUser.Controls.Add(this.picChoose);
            this.panelUser.Controls.Add(this.cirClePictureBox2);
            this.panelUser.Controls.Add(this.picAvatar);
            this.panelUser.Controls.Add(this.lblAuthProvider);
            this.panelUser.Controls.Add(this.lblFullNameDisplay);
            this.panelUser.Controls.Add(this.label6);
            this.panelUser.Controls.Add(this.picBackAccount);
            this.panelUser.Location = new System.Drawing.Point(-90, 84);
            this.panelUser.Name = "panelUser";
            this.panelUser.Size = new System.Drawing.Size(588, 874);
            this.panelUser.TabIndex = 19;
            // 
            // lblAuthProvider
            // 
            this.lblAuthProvider.AutoSize = true;
            this.lblAuthProvider.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAuthProvider.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(62)))), ((int)(((byte)(138)))));
            this.lblAuthProvider.Location = new System.Drawing.Point(275, 845);
            this.lblAuthProvider.Name = "lblAuthProvider";
            this.lblAuthProvider.Size = new System.Drawing.Size(51, 19);
            this.lblAuthProvider.TabIndex = 11;
            this.lblAuthProvider.Text = "Local";
            // 
            // lblFullNameDisplay
            // 
            this.lblFullNameDisplay.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblFullNameDisplay.BackColor = System.Drawing.Color.Transparent;
            this.lblFullNameDisplay.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFullNameDisplay.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblFullNameDisplay.Location = new System.Drawing.Point(91, 331);
            this.lblFullNameDisplay.Name = "lblFullNameDisplay";
            this.lblFullNameDisplay.Size = new System.Drawing.Size(494, 49);
            this.lblFullNameDisplay.TabIndex = 1;
            this.lblFullNameDisplay.Text = "User FullName";
            this.lblFullNameDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Gray;
            this.label6.Location = new System.Drawing.Point(102, 845);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(175, 19);
            this.label6.TabIndex = 10;
            this.label6.Text = "Authentication Method:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(596, 205);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(164, 41);
            this.label1.TabIndex = 2;
            this.label1.Text = "UserName";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(598, 471);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 41);
            this.label2.TabIndex = 3;
            this.label2.Text = "Email";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(598, 339);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(153, 41);
            this.label3.TabIndex = 6;
            this.label3.Text = "FullName";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1420, 65);
            this.panel1.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.label4.Location = new System.Drawing.Point(20, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(206, 27);
            this.label4.TabIndex = 8;
            this.label4.Text = "Account Settings";
            // 
            // btnSaveChanges
            // 
            this.btnSaveChanges.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(62)))), ((int)(((byte)(138)))));
            this.btnSaveChanges.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(62)))), ((int)(((byte)(138)))));
            this.btnSaveChanges.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSaveChanges.BorderRadius = 7;
            this.btnSaveChanges.ButtonText = "Save Changes";
            this.btnSaveChanges.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveChanges.DisabledColor = System.Drawing.Color.Gray;
            this.btnSaveChanges.Iconcolor = System.Drawing.Color.Transparent;
            this.btnSaveChanges.Iconimage = null;
            this.btnSaveChanges.Iconimage_right = null;
            this.btnSaveChanges.Iconimage_right_Selected = null;
            this.btnSaveChanges.Iconimage_Selected = null;
            this.btnSaveChanges.IconMarginLeft = 0;
            this.btnSaveChanges.IconMarginRight = 0;
            this.btnSaveChanges.IconRightVisible = true;
            this.btnSaveChanges.IconRightZoom = 0D;
            this.btnSaveChanges.IconVisible = false;
            this.btnSaveChanges.IconZoom = 90D;
            this.btnSaveChanges.IsTab = false;
            this.btnSaveChanges.Location = new System.Drawing.Point(1131, 744);
            this.btnSaveChanges.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSaveChanges.Name = "btnSaveChanges";
            this.btnSaveChanges.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(62)))), ((int)(((byte)(138)))));
            this.btnSaveChanges.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(119)))), ((int)(((byte)(182)))));
            this.btnSaveChanges.OnHoverTextColor = System.Drawing.Color.White;
            this.btnSaveChanges.selected = false;
            this.btnSaveChanges.Size = new System.Drawing.Size(170, 50);
            this.btnSaveChanges.TabIndex = 18;
            this.btnSaveChanges.Text = "Save Changes";
            this.btnSaveChanges.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSaveChanges.Textcolor = System.Drawing.Color.White;
            this.btnSaveChanges.TextFont = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveChanges.Click += new System.EventHandler(this.BtnSaveChanges_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(598, 600);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(211, 41);
            this.label5.TabIndex = 6;
            this.label5.Text = "Token Hutech";
            // 
            // txtUsername
            // 
            this.txtUsername.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUsername.DefaultText = "";
            this.txtUsername.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtUsername.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtUsername.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUsername.DisabledState.Parent = this.txtUsername;
            this.txtUsername.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUsername.FocusedState.Parent = this.txtUsername;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsername.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUsername.HoverState.Parent = this.txtUsername;
            this.txtUsername.Location = new System.Drawing.Point(602, 254);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(4);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PasswordChar = '\0';
            this.txtUsername.PlaceholderText = "";
            this.txtUsername.SelectedText = "";
            this.txtUsername.ShadowDecoration.Parent = this.txtUsername;
            this.txtUsername.Size = new System.Drawing.Size(699, 61);
            this.txtUsername.TabIndex = 20;
            // 
            // txtFullName
            // 
            this.txtFullName.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.txtFullName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFullName.DefaultText = "";
            this.txtFullName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtFullName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtFullName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFullName.DisabledState.Parent = this.txtFullName;
            this.txtFullName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFullName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFullName.FocusedState.Parent = this.txtFullName;
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFullName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtFullName.HoverState.Parent = this.txtFullName;
            this.txtFullName.Location = new System.Drawing.Point(604, 384);
            this.txtFullName.Margin = new System.Windows.Forms.Padding(4);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.PasswordChar = '\0';
            this.txtFullName.PlaceholderText = "";
            this.txtFullName.SelectedText = "";
            this.txtFullName.ShadowDecoration.Parent = this.txtFullName;
            this.txtFullName.Size = new System.Drawing.Size(699, 61);
            this.txtFullName.TabIndex = 21;
            // 
            // txtEmail
            // 
            this.txtEmail.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.DefaultText = "";
            this.txtEmail.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtEmail.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtEmail.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEmail.DisabledState.Parent = this.txtEmail;
            this.txtEmail.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtEmail.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtEmail.FocusedState.Parent = this.txtEmail;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtEmail.HoverState.Parent = this.txtEmail;
            this.txtEmail.Location = new System.Drawing.Point(602, 510);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PasswordChar = '\0';
            this.txtEmail.PlaceholderText = "";
            this.txtEmail.SelectedText = "";
            this.txtEmail.ShadowDecoration.Parent = this.txtEmail;
            this.txtEmail.Size = new System.Drawing.Size(699, 61);
            this.txtEmail.TabIndex = 22;
            // 
            // txtTokenHutech
            // 
            this.txtTokenHutech.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.txtTokenHutech.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTokenHutech.DefaultText = "";
            this.txtTokenHutech.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtTokenHutech.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtTokenHutech.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTokenHutech.DisabledState.Parent = this.txtTokenHutech;
            this.txtTokenHutech.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTokenHutech.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtTokenHutech.FocusedState.Parent = this.txtTokenHutech;
            this.txtTokenHutech.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTokenHutech.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtTokenHutech.HoverState.Parent = this.txtTokenHutech;
            this.txtTokenHutech.Location = new System.Drawing.Point(604, 639);
            this.txtTokenHutech.Margin = new System.Windows.Forms.Padding(4);
            this.txtTokenHutech.Name = "txtTokenHutech";
            this.txtTokenHutech.PasswordChar = '\0';
            this.txtTokenHutech.PlaceholderText = "";
            this.txtTokenHutech.SelectedText = "";
            this.txtTokenHutech.ShadowDecoration.Parent = this.txtTokenHutech;
            this.txtTokenHutech.Size = new System.Drawing.Size(699, 61);
            this.txtTokenHutech.TabIndex = 23;
            // 
            // picBackAccount
            // 
            this.picBackAccount.Image = ((System.Drawing.Image)(resources.GetObject("picBackAccount.Image")));
            this.picBackAccount.Location = new System.Drawing.Point(90, 1);
            this.picBackAccount.Name = "picBackAccount";
            this.picBackAccount.ShadowDecoration.Parent = this.picBackAccount;
            this.picBackAccount.Size = new System.Drawing.Size(498, 873);
            this.picBackAccount.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBackAccount.TabIndex = 24;
            this.picBackAccount.TabStop = false;
            // 
            // picChoose
            // 
            this.picChoose.BackColor = System.Drawing.Color.DarkGray;
            this.picChoose.BorderRadius = 15;
            this.picChoose.Image = ((System.Drawing.Image)(resources.GetObject("picChoose.Image")));
            this.picChoose.Location = new System.Drawing.Point(390, 258);
            this.picChoose.Name = "picChoose";
            this.picChoose.Size = new System.Drawing.Size(44, 44);
            this.picChoose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picChoose.TabIndex = 12;
            this.picChoose.TabStop = false;
            this.picChoose.Click += new System.EventHandler(this.picChoose_Click);
            // 
            // cirClePictureBox2
            // 
            this.cirClePictureBox2.BorderRadius = 15;
            this.cirClePictureBox2.Location = new System.Drawing.Point(387, 255);
            this.cirClePictureBox2.Name = "cirClePictureBox2";
            this.cirClePictureBox2.Size = new System.Drawing.Size(50, 50);
            this.cirClePictureBox2.TabIndex = 13;
            this.cirClePictureBox2.TabStop = false;
            // 
            // picAvatar
            // 
            this.picAvatar.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.picAvatar.BackColor = System.Drawing.Color.DarkGray;
            this.picAvatar.BorderRadius = 15;
            this.picAvatar.Location = new System.Drawing.Point(237, 110);
            this.picAvatar.Name = "picAvatar";
            this.picAvatar.Size = new System.Drawing.Size(200, 200);
            this.picAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picAvatar.TabIndex = 0;
            this.picAvatar.TabStop = false;
            // 
            // frmAccount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1420, 957);
            this.Controls.Add(this.txtTokenHutech);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.panelUser);
            this.Controls.Add(this.btnSaveChanges);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmAccount";
            this.Text = "Account";
            this.panelUser.ResumeLayout(false);
            this.panelUser.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBackAccount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picChoose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cirClePictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private ns1.BunifuElipse ElipsePanelUser;
        private DesignWinformUI.Custom.CirClePictureBox picAvatar;
        private System.Windows.Forms.Label lblFullNameDisplay;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblAuthProvider;
        private ns1.BunifuFlatButton btnSaveChanges;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panelUser;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private Guna.UI2.WinForms.Guna2TextBox txtFullName;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private DesignWinformUI.Custom.CirClePictureBox picChoose;
        private DesignWinformUI.Custom.CirClePictureBox cirClePictureBox2;
        private Guna.UI2.WinForms.Guna2TextBox txtTokenHutech;
        private Guna.UI2.WinForms.Guna2PictureBox picBackAccount;
    }
}
