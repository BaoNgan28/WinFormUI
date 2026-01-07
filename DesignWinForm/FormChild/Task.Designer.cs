namespace DesignWinForm.FormChild
{
    partial class frmTask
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnPickStartDate = new ns1.BunifuDatepicker();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.listTask = new System.Windows.Forms.DataGridView();
            this.DESCRIPTION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LOCATION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.START = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.END = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NOTE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ElipselistTask = new ns1.BunifuElipse(this.components);
            this.btnAddEvent = new Guna.UI2.WinForms.Guna2Button();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.listTask)).BeginInit();
            this.SuspendLayout();
            // 
            // btnPickStartDate
            // 
            this.btnPickStartDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(4)))), ((int)(((byte)(94)))));
            this.btnPickStartDate.BorderRadius = 15;
            this.btnPickStartDate.ForeColor = System.Drawing.Color.White;
            this.btnPickStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.btnPickStartDate.FormatCustom = null;
            this.btnPickStartDate.Location = new System.Drawing.Point(22, 13);
            this.btnPickStartDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnPickStartDate.Name = "btnPickStartDate";
            this.btnPickStartDate.Size = new System.Drawing.Size(432, 44);
            this.btnPickStartDate.TabIndex = 0;
            this.btnPickStartDate.Value = new System.DateTime(2025, 11, 30, 16, 49, 39, 453);
            this.btnPickStartDate.onValueChanged += new System.EventHandler(this.btnPickStartDate_onValueChanged);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.listTask);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(19, 90);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1383, 797);
            this.flowLayoutPanel1.TabIndex = 2;
            // 
            // listTask
            // 
            this.listTask.AllowUserToAddRows = false;
            this.listTask.AllowUserToDeleteRows = false;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listTask.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            this.listTask.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.listTask.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.listTask.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listTask.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.RaisedHorizontal;
            this.listTask.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(4)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(4)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            this.listTask.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.listTask.ColumnHeadersHeight = 50;
            this.listTask.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.listTask.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.DESCRIPTION,
            this.LOCATION,
            this.START,
            this.END,
            this.NOTE});
            this.listTask.Cursor = System.Windows.Forms.Cursors.Default;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.listTask.DefaultCellStyle = dataGridViewCellStyle17;
            this.listTask.EnableHeadersVisualStyles = false;
            this.listTask.Location = new System.Drawing.Point(3, 3);
            this.listTask.Name = "listTask";
            this.listTask.ReadOnly = true;
            this.listTask.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.listTask.RowHeadersVisible = false;
            this.listTask.RowHeadersWidth = 51;
            this.listTask.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle18.ForeColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.Red;
            this.listTask.RowsDefaultCellStyle = dataGridViewCellStyle18;
            this.listTask.RowTemplate.Height = 50;
            this.listTask.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.listTask.Size = new System.Drawing.Size(1380, 767);
            this.listTask.TabIndex = 1;
            this.listTask.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.listTask_CellDoubleClick);
            this.listTask.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.listTask_CellMouseEnter);
            this.listTask.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.listTask_CellMouseLeave);
            this.listTask.SelectionChanged += new System.EventHandler(this.listTask_SelectionChanged);
            // 
            // DESCRIPTION
            // 
            this.DESCRIPTION.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DESCRIPTION.DefaultCellStyle = dataGridViewCellStyle12;
            this.DESCRIPTION.FillWeight = 400F;
            this.DESCRIPTION.HeaderText = "DESCRIPTION";
            this.DESCRIPTION.MinimumWidth = 150;
            this.DESCRIPTION.Name = "DESCRIPTION";
            this.DESCRIPTION.ReadOnly = true;
            // 
            // LOCATION
            // 
            this.LOCATION.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LOCATION.DefaultCellStyle = dataGridViewCellStyle13;
            this.LOCATION.FillWeight = 200F;
            this.LOCATION.HeaderText = "LOCATION";
            this.LOCATION.MinimumWidth = 150;
            this.LOCATION.Name = "LOCATION";
            this.LOCATION.ReadOnly = true;
            // 
            // START
            // 
            this.START.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.START.DefaultCellStyle = dataGridViewCellStyle14;
            this.START.FillWeight = 200F;
            this.START.HeaderText = "START";
            this.START.MinimumWidth = 150;
            this.START.Name = "START";
            this.START.ReadOnly = true;
            // 
            // END
            // 
            this.END.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.END.DefaultCellStyle = dataGridViewCellStyle15;
            this.END.FillWeight = 200F;
            this.END.HeaderText = "END";
            this.END.MinimumWidth = 150;
            this.END.Name = "END";
            this.END.ReadOnly = true;
            // 
            // NOTE
            // 
            this.NOTE.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle16.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NOTE.DefaultCellStyle = dataGridViewCellStyle16;
            this.NOTE.FillWeight = 350F;
            this.NOTE.HeaderText = "NOTE";
            this.NOTE.MinimumWidth = 150;
            this.NOTE.Name = "NOTE";
            this.NOTE.ReadOnly = true;
            // 
            // ElipselistTask
            // 
            this.ElipselistTask.ElipseRadius = 5;
            this.ElipselistTask.TargetControl = this.listTask;
            // 
            // btnAddEvent
            // 
            this.btnAddEvent.BorderRadius = 20;
            this.btnAddEvent.BorderThickness = 2;
            this.btnAddEvent.CheckedState.Parent = this.btnAddEvent;
            this.btnAddEvent.CustomImages.Parent = this.btnAddEvent;
            this.btnAddEvent.FillColor = System.Drawing.Color.Transparent;
            this.btnAddEvent.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddEvent.ForeColor = System.Drawing.Color.Black;
            this.btnAddEvent.HoverState.Parent = this.btnAddEvent;
            this.btnAddEvent.Location = new System.Drawing.Point(1245, 39);
            this.btnAddEvent.Name = "btnAddEvent";
            this.btnAddEvent.ShadowDecoration.Parent = this.btnAddEvent;
            this.btnAddEvent.Size = new System.Drawing.Size(157, 45);
            this.btnAddEvent.TabIndex = 3;
            this.btnAddEvent.Text = "Add Event";
            this.btnAddEvent.Click += new System.EventHandler(this.btnAddEvent_Click);
            // 
            // frmTask
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1420, 957);
            this.Controls.Add(this.btnAddEvent);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.btnPickStartDate);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmTask";
            this.Text = "Task";
            this.Load += new System.EventHandler(this.frmTask_Load);
            this.flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.listTask)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ns1.BunifuDatepicker btnPickStartDate;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.DataGridView listTask;
        private System.Windows.Forms.DataGridViewTextBoxColumn DESCRIPTION;
        private System.Windows.Forms.DataGridViewTextBoxColumn LOCATION;
        private System.Windows.Forms.DataGridViewTextBoxColumn START;
        private System.Windows.Forms.DataGridViewTextBoxColumn END;
        private System.Windows.Forms.DataGridViewTextBoxColumn NOTE;
        private ns1.BunifuElipse ElipselistTask;
        private Guna.UI2.WinForms.Guna2Button btnAddEvent;
    }
}