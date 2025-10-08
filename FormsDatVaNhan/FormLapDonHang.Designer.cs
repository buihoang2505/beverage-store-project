namespace DoAnNhom5.FormsĐặt_và_nhận
{
    partial class FormLapDonHang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLapDonHang));
            panel1 = new Panel();
            btnX = new Button();
            label1 = new Label();
            panel2 = new Panel();
            txtmhd = new TextBox();
            label4 = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            groupBox1 = new GroupBox();
            dtpngaygiao = new DateTimePicker();
            label5 = new Label();
            txttongtien = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtdg = new TextBox();
            cmbLH = new ComboBox();
            lbLH = new Label();
            txtsl = new TextBox();
            lbMa = new Label();
            groupBox2 = new GroupBox();
            cmbNCC = new ComboBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            lbSDT = new Label();
            lbDiaChi = new Label();
            label6 = new Label();
            label7 = new Label();
            txbSDT = new TextBox();
            txbDiaChi = new TextBox();
            txbTenNCC = new TextBox();
            dataGridViewLDH = new DataGridView();
            btnSua = new Button();
            btnThem = new Button();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLDH).BeginInit();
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
            panel1.TabIndex = 2;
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
            label1.Size = new Size(249, 35);
            label1.TabIndex = 0;
            label1.Text = "PHIẾU NHẬP HÀNG";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            panel2.BackColor = Color.PowderBlue;
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 532);
            panel2.Name = "panel2";
            panel2.Size = new Size(1275, 49);
            panel2.TabIndex = 3;
            // 
            // txtmhd
            // 
            txtmhd.BackColor = SystemColors.Info;
            txtmhd.Location = new Point(7, 50);
            txtmhd.Name = "txtmhd";
            txtmhd.Size = new Size(196, 27);
            txtmhd.TabIndex = 44;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = Color.Maroon;
            label4.Location = new Point(7, 27);
            label4.Name = "label4";
            label4.Size = new Size(92, 20);
            label4.TabIndex = 43;
            label4.Text = "Mã hóa đơn:";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(515, 279);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(8, 8);
            flowLayoutPanel1.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.BackColor = Color.PowderBlue;
            groupBox1.Controls.Add(txtmhd);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(dtpngaygiao);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txttongtien);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtdg);
            groupBox1.Controls.Add(cmbLH);
            groupBox1.Controls.Add(lbLH);
            groupBox1.Controls.Add(txtsl);
            groupBox1.Controls.Add(lbMa);
            groupBox1.Location = new Point(0, 61);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(848, 154);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin các mặt hàng";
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
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.ForeColor = Color.Maroon;
            label5.Location = new Point(613, 81);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 50;
            label5.Text = "Tổng tiền";
            // 
            // txttongtien
            // 
            txttongtien.BackColor = SystemColors.Info;
            txttongtien.Location = new Point(613, 104);
            txttongtien.Name = "txttongtien";
            txttongtien.Size = new Size(196, 27);
            txttongtien.TabIndex = 49;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = Color.Maroon;
            label2.Location = new Point(613, 27);
            label2.Name = "label2";
            label2.Size = new Size(78, 20);
            label2.TabIndex = 46;
            label2.Text = "Ngày giao";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = Color.Maroon;
            label3.Location = new Point(314, 81);
            label3.Name = "label3";
            label3.Size = new Size(62, 20);
            label3.TabIndex = 48;
            label3.Text = "Đơn giá";
            // 
            // txtdg
            // 
            txtdg.BackColor = SystemColors.Info;
            txtdg.Location = new Point(314, 104);
            txtdg.Name = "txtdg";
            txtdg.Size = new Size(196, 27);
            txtdg.TabIndex = 47;
            txtdg.TextChanged += txtdg_TextChanged;
            // 
            // cmbLH
            // 
            cmbLH.BackColor = SystemColors.Info;
            cmbLH.FormattingEnabled = true;
            cmbLH.Location = new Point(314, 50);
            cmbLH.Name = "cmbLH";
            cmbLH.Size = new Size(196, 28);
            cmbLH.TabIndex = 44;
            // 
            // lbLH
            // 
            lbLH.AutoSize = true;
            lbLH.BackColor = Color.Transparent;
            lbLH.ForeColor = Color.Maroon;
            lbLH.Location = new Point(314, 25);
            lbLH.Name = "lbLH";
            lbLH.Size = new Size(97, 20);
            lbLH.TabIndex = 43;
            lbLH.Text = "Mã mặt hàng";
            // 
            // txtsl
            // 
            txtsl.BackColor = SystemColors.Info;
            txtsl.Location = new Point(7, 104);
            txtsl.Name = "txtsl";
            txtsl.Size = new Size(196, 27);
            txtsl.TabIndex = 39;
            txtsl.TextChanged += txtsl_TextChanged;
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
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            groupBox2.BackColor = Color.PowderBlue;
            groupBox2.Controls.Add(cmbNCC);
            groupBox2.Controls.Add(pictureBox4);
            groupBox2.Controls.Add(pictureBox3);
            groupBox2.Controls.Add(pictureBox2);
            groupBox2.Controls.Add(pictureBox1);
            groupBox2.Controls.Add(lbSDT);
            groupBox2.Controls.Add(lbDiaChi);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txbSDT);
            groupBox2.Controls.Add(txbDiaChi);
            groupBox2.Controls.Add(txbTenNCC);
            groupBox2.Location = new Point(854, 61);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(421, 413);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chung";
            // 
            // cmbNCC
            // 
            cmbNCC.BackColor = SystemColors.Info;
            cmbNCC.FormattingEnabled = true;
            cmbNCC.Location = new Point(85, 70);
            cmbNCC.Name = "cmbNCC";
            cmbNCC.Size = new Size(196, 28);
            cmbNCC.TabIndex = 45;
            cmbNCC.SelectedIndexChanged += cmbNCC_SelectedIndexChanged;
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
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(23, 110);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(56, 56);
            pictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox2.TabIndex = 19;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(23, 50);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(56, 56);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 18;
            pictureBox1.TabStop = false;
            // 
            // lbSDT
            // 
            lbSDT.AutoSize = true;
            lbSDT.BackColor = Color.Transparent;
            lbSDT.ForeColor = Color.Maroon;
            lbSDT.Location = new Point(85, 222);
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
            lbDiaChi.Location = new Point(85, 165);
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
            label6.Location = new Point(85, 46);
            label6.Name = "label6";
            label6.Size = new Size(63, 20);
            label6.TabIndex = 15;
            label6.Text = "Mã NCC";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.ForeColor = Color.Maroon;
            label7.Location = new Point(85, 106);
            label7.Name = "label7";
            label7.Size = new Size(68, 20);
            label7.TabIndex = 14;
            label7.Text = "Tên NCC:";
            // 
            // txbSDT
            // 
            txbSDT.BackColor = SystemColors.Info;
            txbSDT.Location = new Point(85, 247);
            txbSDT.Name = "txbSDT";
            txbSDT.ReadOnly = true;
            txbSDT.Size = new Size(196, 27);
            txbSDT.TabIndex = 13;
            // 
            // txbDiaChi
            // 
            txbDiaChi.BackColor = SystemColors.Info;
            txbDiaChi.Location = new Point(85, 189);
            txbDiaChi.Name = "txbDiaChi";
            txbDiaChi.ReadOnly = true;
            txbDiaChi.Size = new Size(196, 27);
            txbDiaChi.TabIndex = 12;
            // 
            // txbTenNCC
            // 
            txbTenNCC.BackColor = SystemColors.Info;
            txbTenNCC.Location = new Point(85, 131);
            txbTenNCC.Name = "txbTenNCC";
            txbTenNCC.ReadOnly = true;
            txbTenNCC.Size = new Size(196, 27);
            txbTenNCC.TabIndex = 11;
            // 
            // dataGridViewLDH
            // 
            dataGridViewLDH.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewLDH.BackgroundColor = Color.LavenderBlush;
            dataGridViewLDH.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLDH.Location = new Point(0, 221);
            dataGridViewLDH.Name = "dataGridViewLDH";
            dataGridViewLDH.ReadOnly = true;
            dataGridViewLDH.RowHeadersWidth = 51;
            dataGridViewLDH.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewLDH.Size = new Size(848, 304);
            dataGridViewLDH.TabIndex = 10;
            dataGridViewLDH.CellContentClick += dataGridViewLDH_CellContentClick;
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
            btnSua.TabIndex = 12;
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
            btnThem.Location = new Point(854, 480);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(211, 45);
            btnThem.TabIndex = 11;
            btnThem.Text = "Lập hóa đơn";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // FormLapDonHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1275, 581);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(dataGridViewLDH);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormLapDonHang";
            Text = "FormLapDonHang";
            Load += FormLapDonHang_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLDH).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Label label4;
        private Button btnX;
        private FlowLayoutPanel flowLayoutPanel1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private DataGridView dataGridViewLDH;
        private ComboBox cmbLH;
        private Label lbLH;
        private Label lbMa;
        private TextBox txtsl;
        private Label label5;
        private TextBox txttongtien;
        private Label label3;
        private TextBox txtdg;
        private Label label2;
        private Label lbSDT;
        private Label lbDiaChi;
        private Label label6;
        private Label label7;
        private TextBox txbSDT;
        private TextBox txbDiaChi;
        private TextBox txbTenNCC;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private ComboBox cmbNCC;
        private DateTimePicker dtpngaygiao;
        private TextBox txtmhd;
        private Button btnSua;
        private Button btnThem;
    }
}