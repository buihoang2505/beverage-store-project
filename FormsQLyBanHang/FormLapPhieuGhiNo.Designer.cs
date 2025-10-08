namespace DoAnNhom5.FormsQLyBanHang
{
    partial class FormLapPhieuGhiNo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLapPhieuGhiNo));
            dataGridViewLDH = new DataGridView();
            btnX = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel2 = new Panel();
            txtmph = new TextBox();
            label4 = new Label();
            btnSua = new Button();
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
            pictureBox3 = new PictureBox();
            groupBox2 = new GroupBox();
            pictureBox5 = new PictureBox();
            label8 = new Label();
            txtslm = new TextBox();
            pictureBox4 = new PictureBox();
            pictureBox2 = new PictureBox();
            lbSDT = new Label();
            lbDiaChi = new Label();
            label7 = new Label();
            txbSDT = new TextBox();
            txbDiaChi = new TextBox();
            txttkh = new TextBox();
            btnThem = new Button();
            panel1 = new Panel();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLDH).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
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
            dataGridViewLDH.TabIndex = 26;
            dataGridViewLDH.CellContentClick += dataGridViewLDH_CellContentClick;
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
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(515, 279);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(8, 8);
            flowLayoutPanel1.TabIndex = 23;
            // 
            // panel2
            // 
            panel2.BackColor = Color.PowderBlue;
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 532);
            panel2.Name = "panel2";
            panel2.Size = new Size(1275, 49);
            panel2.TabIndex = 22;
            // 
            // txtmph
            // 
            txtmph.BackColor = SystemColors.Info;
            txtmph.Location = new Point(7, 50);
            txtmph.Name = "txtmph";
            txtmph.Size = new Size(196, 27);
            txtmph.TabIndex = 44;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = Color.Maroon;
            label4.Location = new Point(9, 29);
            label4.Name = "label4";
            label4.Size = new Size(117, 20);
            label4.TabIndex = 43;
            label4.Text = "Mã phiếu ghi nợ";
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSua.BackColor = Color.FromArgb(255, 192, 192);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = SystemColors.ActiveCaptionText;
            btnSua.Location = new Point(1069, 480);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(206, 45);
            btnSua.TabIndex = 28;
            btnSua.Text = "In phiếu ghi nợ";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.BackColor = Color.PowderBlue;
            groupBox1.Controls.Add(txtmph);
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
            groupBox1.TabIndex = 24;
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
            label5.Location = new Point(614, 82);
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
            label2.Location = new Point(614, 29);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 46;
            label2.Text = "Ngày ghi nợ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.ForeColor = Color.Maroon;
            label3.Location = new Point(315, 82);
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
            lbLH.Location = new Point(315, 26);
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
            lbMa.Location = new Point(9, 82);
            lbMa.Name = "lbMa";
            lbMa.Size = new Size(69, 20);
            lbMa.TabIndex = 42;
            lbMa.Text = "Số lượng";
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
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            groupBox2.BackColor = Color.PowderBlue;
            groupBox2.Controls.Add(pictureBox5);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(txtslm);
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
            groupBox2.TabIndex = 25;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chung";
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(22, 228);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(56, 56);
            pictureBox5.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox5.TabIndex = 25;
            pictureBox5.TabStop = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.ForeColor = Color.Maroon;
            label8.Location = new Point(86, 226);
            label8.Name = "label8";
            label8.Size = new Size(86, 20);
            label8.TabIndex = 24;
            label8.Text = "Số lần mua:";
            // 
            // txtslm
            // 
            txtslm.BackColor = SystemColors.Info;
            txtslm.Location = new Point(84, 250);
            txtslm.Name = "txtslm";
            txtslm.Size = new Size(196, 27);
            txtslm.TabIndex = 23;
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
            lbSDT.Location = new Point(86, 164);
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
            lbDiaChi.Location = new Point(86, 107);
            lbDiaChi.Name = "lbDiaChi";
            lbDiaChi.Size = new Size(58, 20);
            lbDiaChi.TabIndex = 16;
            lbDiaChi.Text = "Địa chỉ:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.ForeColor = Color.Maroon;
            label7.Location = new Point(86, 48);
            label7.Name = "label7";
            label7.Size = new Size(114, 20);
            label7.TabIndex = 14;
            label7.Text = "Tên khách hàng:";
            // 
            // txbSDT
            // 
            txbSDT.BackColor = SystemColors.Info;
            txbSDT.Location = new Point(84, 188);
            txbSDT.Name = "txbSDT";
            txbSDT.Size = new Size(196, 27);
            txbSDT.TabIndex = 13;
            txbSDT.TextChanged += txbSDT_TextChanged;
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
            btnThem.Location = new Point(855, 480);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(208, 45);
            btnThem.TabIndex = 27;
            btnThem.Text = "Lập phiếu ghi nợ";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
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
            panel1.TabIndex = 21;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(561, 9);
            label1.Name = "label1";
            label1.Size = new Size(186, 35);
            label1.TabIndex = 0;
            label1.Text = "PHIẾU GHI NỢ";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FormLapPhieuGhiNo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1275, 581);
            Controls.Add(dataGridViewLDH);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel2);
            Controls.Add(btnSua);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(btnThem);
            Controls.Add(panel1);
            Margin = new Padding(2);
            Name = "FormLapPhieuGhiNo";
            Text = "FormLapPhieuGhiNo";
            Load += FormLapPhieuGhiNo_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewLDH).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewLDH;
        private Button btnX;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel2;
        private TextBox txtmph;
        private Label label4;
        private Button btnSua;
        private GroupBox groupBox1;
        private DateTimePicker dtpngaygiao;
        private Label label5;
        private TextBox txttongtien;
        private Label label2;
        private Label label3;
        private TextBox txtdg;
        private ComboBox cmbLH;
        private Label lbLH;
        private TextBox txtsl;
        private Label lbMa;
        private PictureBox pictureBox3;
        private GroupBox groupBox2;
        private PictureBox pictureBox5;
        private Label label8;
        private TextBox txtslm;
        private PictureBox pictureBox4;
        private PictureBox pictureBox2;
        private Label lbSDT;
        private Label lbDiaChi;
        private Label label7;
        private TextBox txbSDT;
        private TextBox txbDiaChi;
        private TextBox txttkh;
        private Button btnThem;
        private Panel panel1;
        private Label label1;
    }
}