namespace DoAnNhom5.FormsBaoCaoThongKe
{
    partial class FormTKTheoThang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTKTheoThang));
            label2 = new Label();
            grbThongTin = new GroupBox();
            dateTimePicker2 = new DateTimePicker();
            dateTimePicker1 = new DateTimePicker();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            lbLH = new Label();
            lbMa = new Label();
            btnThem = new Button();
            dataGridViewMH = new DataGridView();
            button1 = new Button();
            btnX = new Button();
            grbThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMH).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.BackColor = Color.Lavender;
            label2.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(10, 14);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(890, 80);
            label2.TabIndex = 23;
            label2.Text = "THỐNG KÊ DOANH SỐ";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grbThongTin
            // 
            grbThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            grbThongTin.BackColor = Color.Lavender;
            grbThongTin.Controls.Add(dateTimePicker2);
            grbThongTin.Controls.Add(dateTimePicker1);
            grbThongTin.Controls.Add(pictureBox3);
            grbThongTin.Controls.Add(pictureBox1);
            grbThongTin.Controls.Add(lbLH);
            grbThongTin.Controls.Add(lbMa);
            grbThongTin.Font = new Font("Segoe UI", 10F);
            grbThongTin.Location = new Point(914, 14);
            grbThongTin.Name = "grbThongTin";
            grbThongTin.Size = new Size(352, 454);
            grbThongTin.TabIndex = 20;
            grbThongTin.TabStop = false;
            grbThongTin.Text = "Thông tin";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Format = DateTimePickerFormat.Short;
            dateTimePicker2.Location = new Point(90, 174);
            dateTimePicker2.Margin = new Padding(2);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(210, 30);
            dateTimePicker2.TabIndex = 39;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(90, 114);
            dateTimePicker1.Margin = new Padding(2);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(210, 30);
            dateTimePicker1.TabIndex = 38;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(29, 97);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(56, 56);
            pictureBox3.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox3.TabIndex = 37;
            pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(29, 158);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(56, 56);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 35;
            pictureBox1.TabStop = false;
            // 
            // lbLH
            // 
            lbLH.AutoSize = true;
            lbLH.BackColor = Color.Transparent;
            lbLH.ForeColor = Color.Maroon;
            lbLH.Location = new Point(92, 89);
            lbLH.Name = "lbLH";
            lbLH.Size = new Size(114, 23);
            lbLH.TabIndex = 34;
            lbLH.Text = "Ngày bắt đầu";
            // 
            // lbMa
            // 
            lbMa.AutoSize = true;
            lbMa.BackColor = Color.Transparent;
            lbMa.ForeColor = Color.Maroon;
            lbMa.Location = new Point(92, 149);
            lbMa.Name = "lbMa";
            lbMa.Size = new Size(117, 23);
            lbMa.TabIndex = 33;
            lbMa.Text = "Ngày kết thúc";
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnThem.BackColor = SystemColors.ActiveCaption;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = SystemColors.ActiveCaptionText;
            btnThem.Location = new Point(913, 526);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(352, 45);
            btnThem.TabIndex = 22;
            btnThem.Text = "In danh sách";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // dataGridViewMH
            // 
            dataGridViewMH.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewMH.BackgroundColor = Color.Lavender;
            dataGridViewMH.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMH.Location = new Point(10, 103);
            dataGridViewMH.Name = "dataGridViewMH";
            dataGridViewMH.ReadOnly = true;
            dataGridViewMH.RowHeadersWidth = 51;
            dataGridViewMH.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewMH.Size = new Size(890, 468);
            dataGridViewMH.TabIndex = 21;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button1.BackColor = Color.FromArgb(255, 192, 192);
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(914, 475);
            button1.Name = "button1";
            button1.Size = new Size(352, 45);
            button1.TabIndex = 24;
            button1.Text = "Thống kê";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // btnX
            // 
            btnX.BackColor = Color.Pink;
            btnX.FlatStyle = FlatStyle.Flat;
            btnX.ForeColor = SystemColors.ActiveCaptionText;
            btnX.Image = (Image)resources.GetObject("btnX.Image");
            btnX.Location = new Point(26, 34);
            btnX.Name = "btnX";
            btnX.Size = new Size(35, 35);
            btnX.TabIndex = 25;
            btnX.UseVisualStyleBackColor = false;
            btnX.Click += btnX_Click;
            // 
            // FormTKTheoThang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1275, 581);
            Controls.Add(btnX);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(grbThongTin);
            Controls.Add(btnThem);
            Controls.Add(dataGridViewMH);
            Margin = new Padding(2);
            Name = "FormTKTheoThang";
            Text = "FormTKTheoThang";
            Load += FormTKTheoThang_Load;
            grbThongTin.ResumeLayout(false);
            grbThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMH).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label2;
        private GroupBox grbThongTin;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dateTimePicker1;
        private PictureBox pictureBox3;
        private PictureBox pictureBox1;
        private Label lbLH;
        private Label lbMa;
        private Button btnThem;
        private DataGridView dataGridViewMH;
        private Button button1;
        private Button btnX;
    }
}