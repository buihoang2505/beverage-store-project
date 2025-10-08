namespace DoAnNhom5.FormsDanhMuc
{
    partial class FormUpdateKH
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormUpdateKH));
            dataGridViewKH = new DataGridView();
            btnXoa = new Button();
            grbTimKiem = new GroupBox();
            btnX = new Button();
            txbTimKiem = new TextBox();
            btnSua = new Button();
            btnThem = new Button();
            grbThongTin = new GroupBox();
            txbSDT = new TextBox();
            txbSLM = new TextBox();
            lbSDT = new Label();
            lbSLM = new Label();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            txbMa = new TextBox();
            txbTen = new TextBox();
            txbDiaChi = new TextBox();
            lbTen = new Label();
            lbMa = new Label();
            lbDiaChi = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewKH).BeginInit();
            grbTimKiem.SuspendLayout();
            grbThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewKH
            // 
            dataGridViewKH.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewKH.BackgroundColor = Color.Lavender;
            dataGridViewKH.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewKH.Location = new Point(10, 100);
            dataGridViewKH.Name = "dataGridViewKH";
            dataGridViewKH.RowHeadersWidth = 51;
            dataGridViewKH.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewKH.Size = new Size(890, 469);
            dataGridViewKH.TabIndex = 9;
            dataGridViewKH.CellClick += dataGridViewKH_CellClick;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnXoa.BackColor = Color.FromArgb(192, 255, 255);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = SystemColors.ActiveCaptionText;
            btnXoa.Location = new Point(1162, 524);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(103, 45);
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // grbTimKiem
            // 
            grbTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grbTimKiem.BackColor = Color.Lavender;
            grbTimKiem.Controls.Add(btnX);
            grbTimKiem.Controls.Add(txbTimKiem);
            grbTimKiem.Font = new Font("Segoe UI", 10F);
            grbTimKiem.Location = new Point(10, 12);
            grbTimKiem.Name = "grbTimKiem";
            grbTimKiem.Size = new Size(891, 82);
            grbTimKiem.TabIndex = 8;
            grbTimKiem.TabStop = false;
            grbTimKiem.Text = "Tìm kiếm";
            // 
            // btnX
            // 
            btnX.BackColor = Color.Pink;
            btnX.FlatStyle = FlatStyle.Flat;
            btnX.ForeColor = SystemColors.ActiveCaptionText;
            btnX.Image = (Image)resources.GetObject("btnX.Image");
            btnX.Location = new Point(6, 31);
            btnX.Name = "btnX";
            btnX.Size = new Size(35, 35);
            btnX.TabIndex = 3;
            btnX.UseVisualStyleBackColor = false;
            btnX.Click += btnX_Click;
            // 
            // txbTimKiem
            // 
            txbTimKiem.BackColor = SystemColors.Info;
            txbTimKiem.Location = new Point(58, 36);
            txbTimKiem.Name = "txbTimKiem";
            txbTimKiem.Size = new Size(275, 30);
            txbTimKiem.TabIndex = 0;
            txbTimKiem.TextChanged += txbTimKiem_TextChanged;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSua.BackColor = Color.FromArgb(255, 192, 192);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = SystemColors.ActiveCaptionText;
            btnSua.Location = new Point(1038, 524);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(103, 45);
            btnSua.TabIndex = 5;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnThem.BackColor = SystemColors.ActiveCaption;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = SystemColors.ActiveCaptionText;
            btnThem.Location = new Point(913, 524);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(103, 45);
            btnThem.TabIndex = 4;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // grbThongTin
            // 
            grbThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            grbThongTin.BackColor = Color.Lavender;
            grbThongTin.Controls.Add(pictureBox5);
            grbThongTin.Controls.Add(pictureBox4);
            grbThongTin.Controls.Add(pictureBox3);
            grbThongTin.Controls.Add(pictureBox2);
            grbThongTin.Controls.Add(pictureBox1);
            grbThongTin.Controls.Add(lbSLM);
            grbThongTin.Controls.Add(lbSDT);
            grbThongTin.Controls.Add(lbDiaChi);
            grbThongTin.Controls.Add(lbMa);
            grbThongTin.Controls.Add(lbTen);
            grbThongTin.Controls.Add(txbSLM);
            grbThongTin.Controls.Add(txbSDT);
            grbThongTin.Controls.Add(txbDiaChi);
            grbThongTin.Controls.Add(txbTen);
            grbThongTin.Controls.Add(txbMa);
            grbThongTin.Font = new Font("Segoe UI", 10F);
            grbThongTin.Location = new Point(913, 12);
            grbThongTin.Name = "grbThongTin";
            grbThongTin.Size = new Size(352, 506);
            grbThongTin.TabIndex = 6;
            grbThongTin.TabStop = false;
            grbThongTin.Text = "Thông tin";
            // 
            // txbSDT
            // 
            txbSDT.BackColor = SystemColors.Info;
            txbSDT.Location = new Point(125, 289);
            txbSDT.Name = "txbSDT";
            txbSDT.Size = new Size(196, 30);
            txbSDT.TabIndex = 19;
            // 
            // txbSLM
            // 
            txbSLM.BackColor = SystemColors.Info;
            txbSLM.Location = new Point(125, 348);
            txbSLM.Name = "txbSLM";
            txbSLM.Size = new Size(196, 30);
            txbSLM.TabIndex = 20;
            // 
            // lbSDT
            // 
            lbSDT.AutoSize = true;
            lbSDT.BackColor = Color.Transparent;
            lbSDT.ForeColor = Color.Maroon;
            lbSDT.Location = new Point(125, 263);
            lbSDT.Name = "lbSDT";
            lbSDT.Size = new Size(44, 23);
            lbSDT.TabIndex = 24;
            lbSDT.Text = "SĐT:";
            // 
            // lbSLM
            // 
            lbSLM.AutoSize = true;
            lbSLM.BackColor = Color.Transparent;
            lbSLM.ForeColor = Color.Maroon;
            lbSLM.Location = new Point(125, 322);
            lbSLM.Name = "lbSLM";
            lbSLM.Size = new Size(96, 23);
            lbSLM.TabIndex = 25;
            lbSLM.Text = "Số lần mua";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(63, 274);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(56, 56);
            pictureBox4.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox4.TabIndex = 29;
            pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(63, 332);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(56, 56);
            pictureBox5.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox5.TabIndex = 30;
            pictureBox5.TabStop = false;
            // 
            // txbMa
            // 
            txbMa.BackColor = SystemColors.Info;
            txbMa.Location = new Point(125, 114);
            txbMa.Name = "txbMa";
            txbMa.Size = new Size(196, 30);
            txbMa.TabIndex = 16;
            // 
            // txbTen
            // 
            txbTen.BackColor = SystemColors.Info;
            txbTen.Location = new Point(125, 173);
            txbTen.Name = "txbTen";
            txbTen.Size = new Size(196, 30);
            txbTen.TabIndex = 17;
            // 
            // txbDiaChi
            // 
            txbDiaChi.BackColor = SystemColors.Info;
            txbDiaChi.Location = new Point(125, 230);
            txbDiaChi.Name = "txbDiaChi";
            txbDiaChi.Size = new Size(196, 30);
            txbDiaChi.TabIndex = 18;
            // 
            // lbTen
            // 
            lbTen.AutoSize = true;
            lbTen.BackColor = Color.Transparent;
            lbTen.ForeColor = Color.Maroon;
            lbTen.Location = new Point(125, 147);
            lbTen.Name = "lbTen";
            lbTen.Size = new Size(63, 23);
            lbTen.TabIndex = 21;
            lbTen.Text = "Tên KH";
            // 
            // lbMa
            // 
            lbMa.AutoSize = true;
            lbMa.BackColor = Color.Transparent;
            lbMa.ForeColor = Color.Maroon;
            lbMa.Location = new Point(125, 88);
            lbMa.Name = "lbMa";
            lbMa.Size = new Size(61, 23);
            lbMa.TabIndex = 22;
            lbMa.Text = "Mã KH";
            // 
            // lbDiaChi
            // 
            lbDiaChi.AutoSize = true;
            lbDiaChi.BackColor = Color.Transparent;
            lbDiaChi.ForeColor = Color.Maroon;
            lbDiaChi.Location = new Point(125, 206);
            lbDiaChi.Name = "lbDiaChi";
            lbDiaChi.Size = new Size(66, 23);
            lbDiaChi.TabIndex = 23;
            lbDiaChi.Text = "Địa chỉ:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(63, 99);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(56, 56);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 26;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(63, 159);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(56, 56);
            pictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox2.TabIndex = 27;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(63, 216);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(56, 56);
            pictureBox3.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox3.TabIndex = 28;
            pictureBox3.TabStop = false;
            // 
            // FormUpdateKH
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1275, 581);
            Controls.Add(dataGridViewKH);
            Controls.Add(btnXoa);
            Controls.Add(grbTimKiem);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(grbThongTin);
            Name = "FormUpdateKH";
            Text = "FormUpdateKH";
            Load += FormUpdateKH_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewKH).EndInit();
            grbTimKiem.ResumeLayout(false);
            grbTimKiem.PerformLayout();
            grbThongTin.ResumeLayout(false);
            grbThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewKH;
        private Button btnXoa;
        private GroupBox grbTimKiem;
        private Button btnX;
        private TextBox txbTimKiem;
        private Button btnSua;
        private Button btnThem;
        private GroupBox grbThongTin;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Label lbSLM;
        private Label lbSDT;
        private Label lbDiaChi;
        private Label lbMa;
        private Label lbTen;
        private TextBox txbSLM;
        private TextBox txbSDT;
        private TextBox txbDiaChi;
        private TextBox txbTen;
        private TextBox txbMa;
    }
}