namespace DesignWinformUI
{
    partial class frmCalendar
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
            this.ElipseAskAI = new ns1.BunifuElipse(this.components);
            this.ElipseChat = new ns1.BunifuElipse(this.components);
            this.ElipseShowCalendar = new ns1.BunifuElipse(this.components);
            this.ElipseView = new ns1.BunifuElipse(this.components);
            this.viewCalendar = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)(this.viewCalendar)).BeginInit();
            this.SuspendLayout();
            // 
            // ElipseAskAI
            // 
            this.ElipseAskAI.ElipseRadius = 20;
            this.ElipseAskAI.TargetControl = this;
            // 
            // ElipseChat
            // 
            this.ElipseChat.ElipseRadius = 20;
            this.ElipseChat.TargetControl = this;
            // 
            // ElipseShowCalendar
            // 
            this.ElipseShowCalendar.ElipseRadius = 20;
            this.ElipseShowCalendar.TargetControl = this;
            // 
            // ElipseView
            // 
            this.ElipseView.ElipseRadius = 20;
            this.ElipseView.TargetControl = this.viewCalendar;
            // 
            // viewCalendar
            // 
            this.viewCalendar.AllowExternalDrop = true;
            this.viewCalendar.CreationProperties = null;
            this.viewCalendar.DefaultBackgroundColor = System.Drawing.Color.White;
            this.viewCalendar.Location = new System.Drawing.Point(6, 7);
            this.viewCalendar.Name = "viewCalendar";
            this.viewCalendar.Size = new System.Drawing.Size(1403, 938);
            this.viewCalendar.TabIndex = 0;
            this.viewCalendar.ZoomFactor = 1D;
            // 
            // frmCalendar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1420, 957);
            this.Controls.Add(this.viewCalendar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmCalendar";
            this.Text = "CalendarManage";
            this.Load += new System.EventHandler(this.frmCalendar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.viewCalendar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private ns1.BunifuElipse ElipseAskAI;
        private ns1.BunifuElipse ElipseChat;
        private ns1.BunifuElipse ElipseShowCalendar;
        private ns1.BunifuElipse ElipseView;
        private Microsoft.Web.WebView2.WinForms.WebView2 viewCalendar;
    }
}