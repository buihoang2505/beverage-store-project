namespace DoAnNhom5.FormsQLyBanHang
{
    partial class FormLapHoaDon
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLapHoaDon));
            panel1 = new Panel();
            btnX = new Button();
            label1 = new Label();
            panel2 = new Panel();
            groupBox1 = new GroupBox();
            dateTimePicker1 = new DateTimePicker();
            label8 = new Label();
            txtmhd = new TextBox();
            label5 = new Label();
            txbTongTien = new TextBox();
            label3 = new Label();
            txbDonGia = new TextBox();
            label2 = new Label();
            txbGiamGia = new TextBox();
            lbTen = new Label();
            cmbLH = new ComboBox();
            lbLH = new Label();
            txbSL = new TextBox();
            lbMa = new Label();
            dataGridViewLDH = new DataGridView();
            groupBox2 = new GroupBox();
            pictureBox2 = new PictureBox();
            label7 = new Label();
            txbslkho = new TextBox();
            groupBox3 = new GroupBox();
            txtmkh = new TextBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox5 = new PictureBox();
            lbSDT = new Label();
            lbDiaChi = new Label();
            label6 = new Label();
            label4 = new Label();
            txbSDT = new TextBox();
            txbDiaChi = new TextBox();
            txttkh = new TextBox();
            btnSua = new Button();
            btnThem = new Button();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLDH).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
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
            panel1.TabIndex = 3;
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(561, 9);
            label1.Name = "label1";
            label1.Size = new Size(283, 35);
            label1.TabIndex = 0;
            label1.Text = "HÓA ĐƠN MUA HÀNG";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            panel2.BackColor = Color.PowderBlue;
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 530);
            panel2.Name = "panel2";
            panel2.Size = new Size(1275, 51);
            panel2.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.BackColor = Color.PowderBlue;
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtmhd);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txbTongTien);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txbDonGia);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txbGiamGia);
            groupBox1.Controls.Add(lbTen);
            groupBox1.Controls.Add(cmbLH);
            groupBox1.Controls.Add(lbLH);
            groupBox1.Controls.Add(txbSL);
            groupBox1.Controls.Add(lbMa);
            groupBox1.Location = new Point(0, 61);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(848, 195);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin các mặt hàng";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(264, 160);
            dateTimePicker1.Margin = new Padding(2);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(196, 27);
            dateTimePicker1.TabIndex = 54;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.ForeColor = Color.Maroon;
            label8.Location = new Point(264, 137);
            label8.Name = "label8";
            label8.Size = new Size(69, 20);
            label8.TabIndex = 53;
            label8.Text = "Ngày lập";
            // 
            // txtmhd
            // 
            txtmhd.BackColor = SystemColors.Info;
            txtmhd.Location = new Point(7, 47);
            txtmhd.Name = "txtmhd";
            txtmhd.Size = new Size(196, 27);
            txtmhd.TabIndex = 51;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.Maroon;
            label5.Location = new Point(522, 78);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 50;
            label5.Text = "Tổng tiền";
            // 
            // txbTongTien
            // 
            txbTongTien.BackColor = SystemColors.Info;
            txbTongTien.Location = new Point(522, 104);
            txbTongTien.Name = "txbTongTien";
            txbTongTien.Size = new Size(196, 27);
            txbTongTien.TabIndex = 49;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = Color.Maroon;
            label3.Location = new Point(522, 21);
            label3.Name = "label3";
            label3.Size = new Size(62, 20);
            label3.TabIndex = 48;
            label3.Text = "Đơn giá";
            // 
            // txbDonGia
            // 
            txbDonGia.BackColor = SystemColors.Info;
            txbDonGia.Location = new Point(522, 47);
            txbDonGia.Name = "txbDonGia";
            txbDonGia.ReadOnly = true;
            txbDonGia.Size = new Size(196, 27);
            txbDonGia.TabIndex = 47;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = Color.Maroon;
            label2.Location = new Point(264, 81);
            label2.Name = "label2";
            label2.Size = new Size(69, 20);
            label2.TabIndex = 46;
            label2.Text = "Giảm giá";
            // 
            // txbGiamGia
            // 
            txbGiamGia.BackColor = SystemColors.Info;
            txbGiamGia.Location = new Point(264, 104);
            txbGiamGia.Name = "txbGiamGia";
            txbGiamGia.Size = new Size(196, 27);
            txbGiamGia.TabIndex = 45;
            txbGiamGia.TextChanged += txbGiamGia_TextChanged;
            // 
            // lbTen
            // 
            lbTen.AutoSize = true;
            lbTen.BackColor = Color.Transparent;
            lbTen.ForeColor = Color.Maroon;
            lbTen.Location = new Point(264, 23);
            lbTen.Name = "lbTen";
            lbTen.Size = new Size(99, 20);
            lbTen.TabIndex = 41;
            lbTen.Text = "Tên mặt hàng";
            // 
            // cmbLH
            // 
            cmbLH.BackColor = SystemColors.Info;
            cmbLH.FormattingEnabled = true;
            cmbLH.Location = new Point(264, 46);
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
            lbLH.Location = new Point(7, 24);
            lbLH.Name = "lbLH";
            lbLH.Size = new Size(89, 20);
            lbLH.TabIndex = 43;
            lbLH.Text = "Mã hóa đơn";
            // 
            // txbSL
            // 
            txbSL.BackColor = SystemColors.Info;
            txbSL.Location = new Point(7, 104);
            txbSL.Name = "txbSL";
            txbSL.Size = new Size(196, 27);
            txbSL.TabIndex = 39;
            txbSL.TextChanged += txbSL_TextChanged;
            // 
            // lbMa
            // 
            lbMa.AutoSize = true;
            lbMa.BackColor = Color.Transparent;
            lbMa.ForeColor = Color.Maroon;
            lbMa.Location = new Point(7, 81);
            lbMa.Name = "lbMa";
            lbMa.Size = new Size(69, 20);
            lbMa.TabIndex = 42;
            lbMa.Text = "Số lượng";
            // 
            // dataGridViewLDH
            // 
            dataGridViewLDH.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewLDH.BackgroundColor = Color.LavenderBlush;
            dataGridViewLDH.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLDH.Location = new Point(0, 262);
            dataGridViewLDH.Name = "dataGridViewLDH";
            dataGridViewLDH.ReadOnly = true;
            dataGridViewLDH.RowHeadersWidth = 51;
            dataGridViewLDH.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewLDH.Size = new Size(848, 262);
            dataGridViewLDH.TabIndex = 11;
            dataGridViewLDH.CellContentClick += dataGridViewLDH_CellContentClick;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            groupBox2.BackColor = Color.PowderBlue;
            groupBox2.Controls.Add(pictureBox2);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txbslkho);
            groupBox2.Location = new Point(851, 61);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(421, 106);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin kho";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(24, 32);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(56, 56);
            pictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox2.TabIndex = 19;
            pictureBox2.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.ForeColor = Color.Maroon;
            label7.Location = new Point(86, 27);
            label7.Name = "label7";
            label7.Size = new Size(69, 20);
            label7.TabIndex = 14;
            label7.Text = "Số lượng";
            // 
            // txbslkho
            // 
            txbslkho.BackColor = SystemColors.Info;
            txbslkho.Location = new Point(86, 53);
            txbslkho.Name = "txbslkho";
            txbslkho.ReadOnly = true;
            txbslkho.Size = new Size(196, 27);
            txbslkho.TabIndex = 11;
            // 
            // groupBox3
            // 
            groupBox3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            groupBox3.BackColor = Color.PowderBlue;
            groupBox3.Controls.Add(txtmkh);
            groupBox3.Controls.Add(pictureBox4);
            groupBox3.Controls.Add(pictureBox3);
            groupBox3.Controls.Add(pictureBox1);
            groupBox3.Controls.Add(pictureBox5);
            groupBox3.Controls.Add(lbSDT);
            groupBox3.Controls.Add(lbDiaChi);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(txbSDT);
            groupBox3.Controls.Add(txbDiaChi);
            groupBox3.Controls.Add(txttkh);
            groupBox3.Location = new Point(851, 173);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(421, 304);
            groupBox3.TabIndex = 18;
            groupBox3.TabStop = false;
            groupBox3.Text = "Thông tin chung";
            // 
            // txtmkh
            // 
            txtmkh.BackColor = SystemColors.Info;
            txtmkh.Location = new Point(86, 70);
            txtmkh.Name = "txtmkh";
            txtmkh.Size = new Size(196, 27);
            txtmkh.TabIndex = 22;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(23, 226);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(56, 56);
            pictureBox4.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox4.TabIndex = 21;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(23, 167);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(56, 56);
            pictureBox3.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox3.TabIndex = 20;
            pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(23, 110);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(56, 56);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(23, 50);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(56, 56);
            pictureBox5.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox5.TabIndex = 18;
            pictureBox5.TabStop = false;
            // 
            // lbSDT
            // 
            lbSDT.AutoSize = true;
            lbSDT.BackColor = Color.Transparent;
            lbSDT.ForeColor = Color.Maroon;
            lbSDT.Location = new Point(86, 223);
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
            lbDiaChi.Location = new Point(86, 166);
            lbDiaChi.Name = "lbDiaChi";
            lbDiaChi.Size = new Size(58, 20);
            lbDiaChi.TabIndex = 16;
            lbDiaChi.Text = "Địa chỉ:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.ForeColor = Color.Maroon;
            label6.Location = new Point(86, 48);
            label6.Name = "label6";
            label6.Size = new Size(109, 20);
            label6.TabIndex = 15;
            label6.Text = "Mã khách hàng";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = Color.Maroon;
            label4.Location = new Point(86, 107);
            label4.Name = "label4";
            label4.Size = new Size(114, 20);
            label4.TabIndex = 14;
            label4.Text = "Tên khách hàng:";
            // 
            // txbSDT
            // 
            txbSDT.BackColor = SystemColors.Info;
            txbSDT.Location = new Point(85, 247);
            txbSDT.Name = "txbSDT";
            txbSDT.Size = new Size(196, 27);
            txbSDT.TabIndex = 13;
            // 
            // txbDiaChi
            // 
            txbDiaChi.BackColor = SystemColors.Info;
            txbDiaChi.Location = new Point(85, 189);
            txbDiaChi.Name = "txbDiaChi";
            txbDiaChi.Size = new Size(196, 27);
            txbDiaChi.TabIndex = 12;
            // 
            // txttkh
            // 
            txttkh.BackColor = SystemColors.Info;
            txttkh.Location = new Point(85, 131);
            txttkh.Name = "txttkh";
            txttkh.Size = new Size(196, 27);
            txttkh.TabIndex = 11;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSua.BackColor = Color.FromArgb(255, 192, 192);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = SystemColors.ActiveCaptionText;
            btnSua.Location = new Point(1057, 482);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(215, 42);
            btnSua.TabIndex = 20;
            btnSua.Text = "In hóa đơn";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnThem.BackColor = SystemColors.ActiveCaption;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = SystemColors.ActiveCaptionText;
            btnThem.Location = new Point(851, 482);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(200, 42);
            btnThem.TabIndex = 19;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click_1;
            // 
            // FormLapHoaDon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1275, 581);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(groupBox3);
            Controls.Add(dataGridViewLDH);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormLapHoaDon";
            Text = "FormLapHoaDon";
            Load += FormLapHoaDon_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLDH).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnX;
        private Label label1;
        private Panel panel2;
        private GroupBox groupBox1;
        private Label label5;
        private TextBox txbTongTien;
        private Label label3;
        private TextBox txbDonGia;
        private Label label2;
        private TextBox txbGiamGia;
        private Label lbTen;
        private ComboBox cmbLH;
        private Label lbLH;
        private TextBox txbSL;
        private Label lbMa;
        private DataGridView dataGridViewLDH;
        private TextBox txtmhd;
        private GroupBox groupBox2;
        private PictureBox pictureBox2;
        private Label label7;
        private TextBox txbslkho;
        private GroupBox groupBox3;
        private TextBox txtmkh;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox1;
        private PictureBox pictureBox5;
        private Label lbSDT;
        private Label lbDiaChi;
        private Label label6;
        private Label label4;
        private TextBox txbSDT;
        private TextBox txbDiaChi;
        private TextBox txttkh;
        private Button btnSua;
        private Button btnThem;
        private DateTimePicker dateTimePicker1;
        private Label label8;
    }
}