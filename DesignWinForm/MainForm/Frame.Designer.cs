using System.Drawing;

namespace DesignWinformUI
{
    partial class frmFrame
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

         
        private static Custom.CirClePictureBox _globalPicAvt;
        public static ns1.BunifuCustomLabel _lblName;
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFrame));
            this.Move = new ns1.BunifuDragControl(this.components);
            this.panelTitle = new System.Windows.Forms.Panel();
            this.btnMinimize = new ns1.BunifuImageButton();
            this.btnClose = new ns1.BunifuImageButton();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblName = new ns1.BunifuCustomLabel();
            this.flowPanelSideBar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnHome = new ns1.BunifuFlatButton();
            this.btnCalendar = new ns1.BunifuFlatButton();
            this.btnTask = new ns1.BunifuFlatButton();
            this.btnAccount = new ns1.BunifuFlatButton();
            this.separateSidebar = new ns1.BunifuGradientPanel();
            this.picAvt = new DesignWinformUI.Custom.CirClePictureBox();
            this.ElipseFrame = new ns1.BunifuElipse(this.components);
            this.ElipseseparateSidebar = new ns1.BunifuElipse(this.components);
            this.panelBody = new System.Windows.Forms.Panel();
            this.ElipsebtnHome = new ns1.BunifuElipse(this.components);
            this.ElipsebtnCalendar = new ns1.BunifuElipse(this.components);
            this.ElipsebtnTask = new ns1.BunifuElipse(this.components);
            this.ElipsebtnAccount = new ns1.BunifuElipse(this.components);
            this.panelTitle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnMinimize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.panelSidebar.SuspendLayout();
            this.panel1.SuspendLayout();
            this.flowPanelSideBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAvt)).BeginInit();
            this.SuspendLayout();
            // 
            // Move
            // 
            this.Move.Fixed = true;
            this.Move.Horizontal = true;
            this.Move.TargetControl = this.panelTitle;
            this.Move.Vertical = true;
            // 
            // panelTitle
            // 
            this.panelTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(62)))), ((int)(((byte)(138)))));
            this.panelTitle.Controls.Add(this.btnMinimize);
            this.panelTitle.Controls.Add(this.btnClose);
            this.panelTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitle.Location = new System.Drawing.Point(0, 0);
            this.panelTitle.Name = "panelTitle";
            this.panelTitle.Size = new System.Drawing.Size(1631, 27);
            this.panelTitle.TabIndex = 3;
            // 
            // btnMinimize
            // 
            this.btnMinimize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(62)))), ((int)(((byte)(138)))));
            this.btnMinimize.Image = ((System.Drawing.Image)(resources.GetObject("btnMinimize.Image")));
            this.btnMinimize.ImageActive = null;
            this.btnMinimize.Location = new System.Drawing.Point(1532, -15);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(42, 36);
            this.btnMinimize.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.btnMinimize.TabIndex = 5;
            this.btnMinimize.TabStop = false;
            this.btnMinimize.Zoom = 10;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(62)))), ((int)(((byte)(138)))));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageActive = null;
            this.btnClose.Location = new System.Drawing.Point(1567, -1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(60, 28);
            this.btnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnClose.TabIndex = 4;
            this.btnClose.TabStop = false;
            this.btnClose.Zoom = 10;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click_);
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(62)))), ((int)(((byte)(138)))));
            this.panelSidebar.Controls.Add(this.panel1);
            this.panelSidebar.Controls.Add(this.flowPanelSideBar);
            this.panelSidebar.Controls.Add(this.separateSidebar);
            this.panelSidebar.Controls.Add(this.picAvt);
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(210, 985);
            this.panelSidebar.TabIndex = 2;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblName);
            this.panel1.Location = new System.Drawing.Point(3, 118);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(205, 31);
            this.panel1.TabIndex = 0;
            // 
            // lblName
            // 
            this.lblName.Font = new System.Drawing.Font("Rockwell", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.White;
            this.lblName.Location = new System.Drawing.Point(3, 2);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(204, 31);
            this.lblName.TabIndex = 4;
            this.lblName.Text = "BAO NGAN";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblName.Click += new System.EventHandler(this.lblName_Click);
            // 
            // flowPanelSideBar
            // 
            this.flowPanelSideBar.Controls.Add(this.btnHome);
            this.flowPanelSideBar.Controls.Add(this.btnCalendar);
            this.flowPanelSideBar.Controls.Add(this.btnTask);
            this.flowPanelSideBar.Controls.Add(this.btnAccount);
            this.flowPanelSideBar.Location = new System.Drawing.Point(1, 190);
            this.flowPanelSideBar.Name = "flowPanelSideBar";
            this.flowPanelSideBar.Size = new System.Drawing.Size(203, 301);
            this.flowPanelSideBar.TabIndex = 5;
            // 
            // btnHome
            // 
            this.btnHome.Activecolor = System.Drawing.Color.Transparent;
            this.btnHome.BackColor = System.Drawing.Color.Transparent;
            this.btnHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHome.BorderRadius = 0;
            this.btnHome.ButtonText = "  HOME";
            this.btnHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHome.DisabledColor = System.Drawing.Color.Gray;
            this.btnHome.Iconcolor = System.Drawing.Color.Transparent;
            this.btnHome.Iconimage = ((System.Drawing.Image)(resources.GetObject("btnHome.Iconimage")));
            this.btnHome.Iconimage_right = null;
            this.btnHome.Iconimage_right_Selected = null;
            this.btnHome.Iconimage_Selected = null;
            this.btnHome.IconMarginLeft = 0;
            this.btnHome.IconMarginRight = 0;
            this.btnHome.IconRightVisible = true;
            this.btnHome.IconRightZoom = 0D;
            this.btnHome.IconVisible = true;
            this.btnHome.IconZoom = 48D;
            this.btnHome.IsTab = false;
            this.btnHome.Location = new System.Drawing.Point(4, 4);
            this.btnHome.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnHome.Name = "btnHome";
            this.btnHome.Normalcolor = System.Drawing.Color.Transparent;
            this.btnHome.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(119)))), ((int)(((byte)(182)))));
            this.btnHome.OnHoverTextColor = System.Drawing.Color.White;
            this.btnHome.selected = false;
            this.btnHome.Size = new System.Drawing.Size(201, 59);
            this.btnHome.TabIndex = 4;
            this.btnHome.Text = "  HOME";
            this.btnHome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHome.Textcolor = System.Drawing.Color.White;
            this.btnHome.TextFont = new System.Drawing.Font("Rockwell", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnCalendar
            // 
            this.btnCalendar.Activecolor = System.Drawing.Color.Transparent;
            this.btnCalendar.BackColor = System.Drawing.Color.Transparent;
            this.btnCalendar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCalendar.BorderRadius = 0;
            this.btnCalendar.ButtonText = "  CALENDAR";
            this.btnCalendar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalendar.DisabledColor = System.Drawing.Color.Gray;
            this.btnCalendar.Iconcolor = System.Drawing.Color.Transparent;
            this.btnCalendar.Iconimage = ((System.Drawing.Image)(resources.GetObject("btnCalendar.Iconimage")));
            this.btnCalendar.Iconimage_right = null;
            this.btnCalendar.Iconimage_right_Selected = null;
            this.btnCalendar.Iconimage_Selected = null;
            this.btnCalendar.IconMarginLeft = 0;
            this.btnCalendar.IconMarginRight = 0;
            this.btnCalendar.IconRightVisible = true;
            this.btnCalendar.IconRightZoom = 0D;
            this.btnCalendar.IconVisible = true;
            this.btnCalendar.IconZoom = 42D;
            this.btnCalendar.IsTab = false;
            this.btnCalendar.Location = new System.Drawing.Point(4, 71);
            this.btnCalendar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCalendar.Name = "btnCalendar";
            this.btnCalendar.Normalcolor = System.Drawing.Color.Transparent;
            this.btnCalendar.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(119)))), ((int)(((byte)(182)))));
            this.btnCalendar.OnHoverTextColor = System.Drawing.Color.White;
            this.btnCalendar.selected = false;
            this.btnCalendar.Size = new System.Drawing.Size(201, 59);
            this.btnCalendar.TabIndex = 5;
            this.btnCalendar.Text = "  CALENDAR";
            this.btnCalendar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCalendar.Textcolor = System.Drawing.Color.White;
            this.btnCalendar.TextFont = new System.Drawing.Font("Rockwell", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalendar.Click += new System.EventHandler(this.btnCalendar_Click);
            // 
            // btnTask
            // 
            this.btnTask.Activecolor = System.Drawing.Color.Transparent;
            this.btnTask.BackColor = System.Drawing.Color.Transparent;
            this.btnTask.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnTask.BorderRadius = 0;
            this.btnTask.ButtonText = "  TASK";
            this.btnTask.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTask.DisabledColor = System.Drawing.Color.Gray;
            this.btnTask.Iconcolor = System.Drawing.Color.Transparent;
            this.btnTask.Iconimage = ((System.Drawing.Image)(resources.GetObject("btnTask.Iconimage")));
            this.btnTask.Iconimage_right = null;
            this.btnTask.Iconimage_right_Selected = null;
            this.btnTask.Iconimage_Selected = null;
            this.btnTask.IconMarginLeft = 0;
            this.btnTask.IconMarginRight = 0;
            this.btnTask.IconRightVisible = true;
            this.btnTask.IconRightZoom = 0D;
            this.btnTask.IconVisible = true;
            this.btnTask.IconZoom = 45D;
            this.btnTask.IsTab = false;
            this.btnTask.Location = new System.Drawing.Point(4, 138);
            this.btnTask.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTask.Name = "btnTask";
            this.btnTask.Normalcolor = System.Drawing.Color.Transparent;
            this.btnTask.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(119)))), ((int)(((byte)(182)))));
            this.btnTask.OnHoverTextColor = System.Drawing.Color.White;
            this.btnTask.selected = false;
            this.btnTask.Size = new System.Drawing.Size(201, 59);
            this.btnTask.TabIndex = 6;
            this.btnTask.Text = "  TASK";
            this.btnTask.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTask.Textcolor = System.Drawing.Color.White;
            this.btnTask.TextFont = new System.Drawing.Font("Rockwell", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTask.Click += new System.EventHandler(this.btnTask_Click);
            // 
            // btnAccount
            // 
            this.btnAccount.Activecolor = System.Drawing.Color.Transparent;
            this.btnAccount.BackColor = System.Drawing.Color.Transparent;
            this.btnAccount.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAccount.BorderRadius = 0;
            this.btnAccount.ButtonText = "  ACCOUNT";
            this.btnAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccount.DisabledColor = System.Drawing.Color.Gray;
            this.btnAccount.Iconcolor = System.Drawing.Color.Transparent;
            this.btnAccount.Iconimage = ((System.Drawing.Image)(resources.GetObject("btnAccount.Iconimage")));
            this.btnAccount.Iconimage_right = null;
            this.btnAccount.Iconimage_right_Selected = null;
            this.btnAccount.Iconimage_Selected = null;
            this.btnAccount.IconMarginLeft = 0;
            this.btnAccount.IconMarginRight = 0;
            this.btnAccount.IconRightVisible = true;
            this.btnAccount.IconRightZoom = 0D;
            this.btnAccount.IconVisible = true;
            this.btnAccount.IconZoom = 45D;
            this.btnAccount.IsTab = false;
            this.btnAccount.Location = new System.Drawing.Point(4, 205);
            this.btnAccount.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAccount.Name = "btnAccount";
            this.btnAccount.Normalcolor = System.Drawing.Color.Transparent;
            this.btnAccount.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(119)))), ((int)(((byte)(182)))));
            this.btnAccount.OnHoverTextColor = System.Drawing.Color.White;
            this.btnAccount.selected = false;
            this.btnAccount.Size = new System.Drawing.Size(201, 59);
            this.btnAccount.TabIndex = 7;
            this.btnAccount.Text = "  ACCOUNT";
            this.btnAccount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAccount.Textcolor = System.Drawing.Color.White;
            this.btnAccount.TextFont = new System.Drawing.Font("Rockwell", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAccount.Click += new System.EventHandler(this.btnAccount_Click);
            // 
            // separateSidebar
            // 
            this.separateSidebar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("separateSidebar.BackgroundImage")));
            this.separateSidebar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.separateSidebar.GradientBottomLeft = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(4)))), ((int)(((byte)(94)))));
            this.separateSidebar.GradientBottomRight = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.separateSidebar.GradientTopLeft = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(4)))), ((int)(((byte)(94)))));
            this.separateSidebar.GradientTopRight = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(224)))), ((int)(((byte)(239)))));
            this.separateSidebar.Location = new System.Drawing.Point(0, 155);
            this.separateSidebar.Name = "separateSidebar";
            this.separateSidebar.Quality = 10;
            this.separateSidebar.Size = new System.Drawing.Size(210, 10);
            this.separateSidebar.TabIndex = 4;
            // 
            // picAvt
            // 
            this.picAvt.BackColor = System.Drawing.Color.White;
            this.picAvt.BorderRadius = 15;
            this.picAvt.Image = ((System.Drawing.Image)(resources.GetObject("picAvt.Image")));
            this.picAvt.Location = new System.Drawing.Point(55, 12);
            this.picAvt.Name = "picAvt";
            this.picAvt.Size = new System.Drawing.Size(102, 102);
            this.picAvt.TabIndex = 4;
            this.picAvt.TabStop = false;
            this.picAvt.Click += new System.EventHandler(this.picAvt_Click);
            // 
            // ElipseFrame
            // 
            this.ElipseFrame.ElipseRadius = 15;
            this.ElipseFrame.TargetControl = this;
            // 
            // ElipseseparateSidebar
            // 
            this.ElipseseparateSidebar.ElipseRadius = 20;
            this.ElipseseparateSidebar.TargetControl = this.separateSidebar;
            // 
            // panelBody
            // 
            this.panelBody.BackColor = System.Drawing.Color.Transparent;
            this.panelBody.Location = new System.Drawing.Point(210, 27);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(1420, 957);
            this.panelBody.TabIndex = 4;
            // 
            // ElipsebtnHome
            // 
            this.ElipsebtnHome.ElipseRadius = 20;
            this.ElipsebtnHome.TargetControl = this.btnHome;
            // 
            // ElipsebtnCalendar
            // 
            this.ElipsebtnCalendar.ElipseRadius = 20;
            this.ElipsebtnCalendar.TargetControl = this.btnCalendar;
            // 
            // ElipsebtnTask
            // 
            this.ElipsebtnTask.ElipseRadius = 20;
            this.ElipsebtnTask.TargetControl = this.btnTask;
            // 
            // ElipsebtnAccount
            // 
            this.ElipsebtnAccount.ElipseRadius = 20;
            this.ElipsebtnAccount.TargetControl = this.btnAccount;
            // 
            // frmFrame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1631, 985);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelSidebar);
            this.Controls.Add(this.panelTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmFrame";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.frmFrame_Load);
            this.panelTitle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnMinimize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.panelSidebar.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.flowPanelSideBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picAvt)).EndInit();
            this.ResumeLayout(false);

        }
        // thêm phương thức static để cập nhật avatar từ các form con
        public static void CapNhatAvatar(Image anhMoi)
        {
            if (_globalPicAvt != null)
            {
                _globalPicAvt.Image = anhMoi;
            }
        }
        // thêm phương thức static để cập nhật tên người dùng từ các form con
        public static void CapNhatTenNguoiDung(string tenMoi)
        {
            if (_lblName != null)
            {
                _lblName.Text = tenMoi;
            }
        }
        #endregion
        private ns1.BunifuDragControl Move;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelTitle;
        private ns1.BunifuImageButton btnClose;
        private ns1.BunifuElipse ElipseFrame;
        private Custom.CirClePictureBox picAvt;

        private ns1.BunifuFlatButton btnHome;
        private ns1.BunifuGradientPanel separateSidebar;
        private ns1.BunifuElipse ElipseseparateSidebar;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.FlowLayoutPanel flowPanelSideBar;
        private ns1.BunifuFlatButton btnCalendar;
        private ns1.BunifuFlatButton btnTask;
        private ns1.BunifuFlatButton btnAccount;
        private ns1.BunifuElipse ElipsebtnHome;
        private ns1.BunifuElipse ElipsebtnCalendar;
        private ns1.BunifuElipse ElipsebtnTask;
        private ns1.BunifuElipse ElipsebtnAccount;
        private System.Windows.Forms.Panel panel1;
        private ns1.BunifuImageButton btnMinimize;
        public ns1.BunifuCustomLabel lblName;
    }
}

