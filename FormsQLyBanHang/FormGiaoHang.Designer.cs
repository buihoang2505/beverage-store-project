namespace DoAnNhom5.FormsQLyBanHang
{
    partial class FormGiaoHang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGiaoHang));
            pictureBox2 = new PictureBox();
            lbSDT = new Label();
            lbDiaChi = new Label();
            txtmpgh = new TextBox();
            label4 = new Label();
            pictureBox4 = new PictureBox();
            dtpngaygiao = new DateTimePicker();
            txbSDT = new TextBox();
            label2 = new Label();
            cmbLH = new ComboBox();
            lbLH = new Label();
            txbDiaChi = new TextBox();
            txttkh = new TextBox();
            btnThem = new Button();
            label7 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            pictureBox3 = new PictureBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel2 = new Panel();
            btnSua = new Button();
            groupBox1 = new GroupBox();
            panel1 = new Panel();
            btnX = new Button();
            dataGridViewLDH = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLDH).BeginInit();
            SuspendLayout();
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(22, 50);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(56, 56);
            pictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox2.TabIndex = 19;
            pictureBox2.TabStop = false;
            // 
            // lbSDT
            // 
            lbSDT.AutoSize = true;
            lbSDT.BackColor = Color.Transparent;
            lbSDT.ForeColor = Color.Maroon;
            lbSDT.Location = new Point(86, 165);
            lbSDT.Name = "lbSDT";
            lbSDT.Size = new Size(39, 20);
            lbSDT.TabIndex = 17;
            lbSDT.Text = "SĐT:";
            // 
            // lbDiaChi
            // 
            lbDiaChi.AutoSize = true;
            lbDiaChi.BackColor = Color.Transparent;
            lbDiaChi.ForeColor = Color.Maroon;
            lbDiaChi.Location = new Point(86, 108);
            lbDiaChi.Name = "lbDiaChi";
            lbDiaChi.Size = new Size(58, 20);
            lbDiaChi.TabIndex = 16;
            lbDiaChi.Text = "Địa chỉ:";
            // 
            // txtmpgh
            // 
            txtmpgh.BackColor = SystemColors.Info;
            txtmpgh.Location = new Point(7, 50);
            txtmpgh.Name = "txtmpgh";
            txtmpgh.Size = new Size(196, 27);
            txtmpgh.TabIndex = 44;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = Color.Maroon;
            label4.Location = new Point(10, 30);
            label4.Name = "label4";
            label4.Size = new Size(142, 20);
            label4.TabIndex = 43;
            label4.Text = "Mã phiếu giao hàng";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(22, 169);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(56, 56);
            pictureBox4.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox4.TabIndex = 21;
            pictureBox4.TabStop = false;
            // 
            // dtpngaygiao
            // 
            dtpngaygiao.CalendarMonthBackground = SystemColors.Info;
            dtpngaygiao.Format = DateTimePickerFormat.Short;
            dtpngaygiao.Location = new Point(613, 50);
            dtpngaygiao.Margin = new Padding(2);
            dtpngaygiao.Name = "dtpngaygiao";
            dtpngaygiao.Size = new Size(196, 27);
            dtpngaygiao.TabIndex = 51;
            // 
            // txbSDT
            // 
            txbSDT.BackColor = SystemColors.Info;
            txbSDT.Location = new Point(84, 188);
            txbSDT.Name = "txbSDT";
            txbSDT.Size = new Size(196, 27);
            txbSDT.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = Color.Maroon;
            label2.Location = new Point(615, 30);
            label2.Name = "label2";
            label2.Size = new Size(78, 20);
            label2.TabIndex = 46;
            label2.Text = "Ngày giao";
            // 
            // cmbLH
            // 
            cmbLH.BackColor = SystemColors.Info;
            cmbLH.FormattingEnabled = true;
            cmbLH.Location = new Point(314, 50);
            cmbLH.Name = "cmbLH";
            cmbLH.Size = new Size(196, 28);
            cmbLH.TabIndex = 44;
            cmbLH.SelectedIndexChanged += cmbLH_SelectedIndexChanged;
            // 
            // lbLH
            // 
            lbLH.AutoSize = true;
            lbLH.BackColor = Color.Transparent;
            lbLH.ForeColor = Color.Maroon;
            lbLH.Location = new Point(316, 27);
            lbLH.Name = "lbLH";
            lbLH.Size = new Size(97, 20);
            lbLH.TabIndex = 43;
            lbLH.Text = "Mã đơn hàng";
            // 
            // txbDiaChi
            // 
            txbDiaChi.BackColor = SystemColors.Info;
            txbDiaChi.Location = new Point(84, 130);
            txbDiaChi.Name = "txbDiaChi";
            txbDiaChi.Size = new Size(196, 27);
            txbDiaChi.TabIndex = 12;
            // 
            // txttkh
            // 
            txttkh.BackColor = SystemColors.Info;
            txttkh.Location = new Point(84, 72);
            txttkh.Name = "txttkh";
            txttkh.Size = new Size(196, 27);
            txttkh.TabIndex = 11;
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnThem.BackColor = SystemColors.ActiveCaption;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = SystemColors.ActiveCaptionText;
            btnThem.Location = new Point(854, 480);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(211, 45);
            btnThem.TabIndex = 35;
            btnThem.Text = "Lập giao hàng";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.ForeColor = Color.Maroon;
            label7.Location = new Point(86, 49);
            label7.Name = "label7";
            label7.Size = new Size(114, 20);
            label7.TabIndex = 14;
            label7.Text = "Tên khách hàng:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(515, 9);
            label1.Name = "label1";
            label1.Size = new Size(240, 35);
            label1.TabIndex = 0;
            label1.Text = "PHIẾU GIAO HÀNG";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            groupBox2.BackColor = Color.PowderBlue;
            groupBox2.Controls.Add(pictureBox4);
            groupBox2.Controls.Add(pictureBox3);
            groupBox2.Controls.Add(pictureBox2);
            groupBox2.Controls.Add(lbSDT);
            groupBox2.Controls.Add(lbDiaChi);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txbSDT);
            groupBox2.Controls.Add(txbDiaChi);
            groupBox2.Controls.Add(txttkh);
            groupBox2.Location = new Point(854, 61);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(421, 413);
            groupBox2.TabIndex = 33;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chung";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(22, 110);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(56, 56);
            pictureBox3.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox3.TabIndex = 20;
            pictureBox3.TabStop = false;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(515, 279);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(8, 8);
            flowLayoutPanel1.TabIndex = 31;
            // 
            // panel2
            // 
            panel2.BackColor = Color.PowderBlue;
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 532);
            panel2.Name = "panel2";
            panel2.Size = new Size(1275, 49);
            panel2.TabIndex = 30;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSua.BackColor = Color.FromArgb(255, 192, 192);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = SystemColors.ActiveCaptionText;
            btnSua.Location = new Point(1071, 480);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(204, 45);
            btnSua.TabIndex = 36;
            btnSua.Text = "In phiếu hẹn";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.BackColor = Color.PowderBlue;
            groupBox1.Controls.Add(txtmpgh);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(dtpngaygiao);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cmbLH);
            groupBox1.Controls.Add(lbLH);
            groupBox1.Location = new Point(0, 61);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(848, 106);
            groupBox1.TabIndex = 32;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin các mặt hàng";
            // 
            // panel1
            // 
            panel1.BackColor = Color.PowderBlue;
            panel1.Controls.Add(btnX);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1275, 55);
            panel1.TabIndex = 29;
            // 
            // btnX
            // 
            btnX.BackColor = Color.Pink;
            btnX.FlatStyle = FlatStyle.Flat;
            btnX.ForeColor = SystemColors.ActiveCaptionText;
            btnX.Image = (Image)resources.GetObject("btnX.Image");
            btnX.Location = new Point(12, 9);
            btnX.Name = "btnX";
            btnX.Size = new Size(35, 35);
            btnX.TabIndex = 4;
            btnX.UseVisualStyleBackColor = false;
            btnX.Click += btnX_Click;
            // 
            // dataGridViewLDH
            // 
            dataGridViewLDH.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewLDH.BackgroundColor = Color.LavenderBlush;
            dataGridViewLDH.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLDH.Location = new Point(0, 169);
            dataGridViewLDH.Name = "dataGridViewLDH";
            dataGridViewLDH.ReadOnly = true;
            dataGridViewLDH.RowHeadersWidth = 51;
            dataGridViewLDH.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewLDH.Size = new Size(848, 356);
            dataGridViewLDH.TabIndex = 34;
            dataGridViewLDH.CellContentClick += dataGridViewLDH_CellContentClick;
            // 
            // FormGiaoHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1275, 581);
            Controls.Add(btnThem);
            Controls.Add(groupBox2);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel2);
            Controls.Add(btnSua);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Controls.Add(dataGridViewLDH);
            Margin = new Padding(2);
            Name = "FormGiaoHang";
            Text = "FormGiaoHang";
            Load += FormGiaoHang_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLDH).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox2;
        private Label lbSDT;
        private Label lbDiaChi;
        private TextBox txtmpgh;
        private Label label4;
        private PictureBox pictureBox4;
        private DateTimePicker dtpngaygiao;
        private TextBox txbSDT;
        private Label label2;
        private ComboBox cmbLH;
        private Label lbLH;
        private TextBox txbDiaChi;
        private TextBox txttkh;
        private Button btnThem;
        private Label label7;
        private Label label1;
        private GroupBox groupBox2;
        private PictureBox pictureBox3;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel2;
        private Button btnSua;
        private GroupBox groupBox1;
        private Panel panel1;
        private Button btnX;
        private DataGridView dataGridViewLDH;
    }
}