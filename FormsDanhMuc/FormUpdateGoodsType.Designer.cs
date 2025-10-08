namespace DoAnNhom5.FormsDanhMuc
{
    partial class FormUpdateGoodsType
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormUpdateGoodsType));
            dataGridViewMH = new DataGridView();
            grbTimKiem = new GroupBox();
            btnX = new Button();
            txbTimKiem = new TextBox();
            grbThongTin = new GroupBox();
            pictureBox4 = new PictureBox();
            lbDiaChi = new Label();
            txbGia = new TextBox();
            cmbLH = new ComboBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            lbLH = new Label();
            lbMa = new Label();
            lbTen = new Label();
            txbTen = new TextBox();
            txbMa = new TextBox();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            pictureBox5 = new PictureBox();
            label1 = new Label();
            txtsl = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMH).BeginInit();
            grbTimKiem.SuspendLayout();
            grbThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewMH
            // 
            dataGridViewMH.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewMH.BackgroundColor = Color.Lavender;
            dataGridViewMH.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMH.Location = new Point(12, 125);
            dataGridViewMH.Margin = new Padding(4);
            dataGridViewMH.Name = "dataGridViewMH";
            dataGridViewMH.ReadOnly = true;
            dataGridViewMH.RowHeadersWidth = 51;
            dataGridViewMH.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewMH.Size = new Size(1112, 586);
            dataGridViewMH.TabIndex = 9;
            dataGridViewMH.CellClick += dataGridViewMH_CellClick;
            // 
            // grbTimKiem
            // 
            grbTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grbTimKiem.BackColor = Color.Lavender;
            grbTimKiem.Controls.Add(btnX);
            grbTimKiem.Controls.Add(txbTimKiem);
            grbTimKiem.Font = new Font("Segoe UI", 10F);
            grbTimKiem.Location = new Point(12, 15);
            grbTimKiem.Margin = new Padding(4);
            grbTimKiem.Name = "grbTimKiem";
            grbTimKiem.Padding = new Padding(4);
            grbTimKiem.Size = new Size(1114, 102);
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
            btnX.Location = new Point(8, 39);
            btnX.Margin = new Padding(4);
            btnX.Name = "btnX";
            btnX.Size = new Size(44, 44);
            btnX.TabIndex = 3;
            btnX.UseVisualStyleBackColor = false;
            btnX.Click += btnX_Click;
            // 
            // txbTimKiem
            // 
            txbTimKiem.BackColor = SystemColors.Info;
            txbTimKiem.Location = new Point(72, 45);
            txbTimKiem.Margin = new Padding(4);
            txbTimKiem.Name = "txbTimKiem";
            txbTimKiem.Size = new Size(343, 34);
            txbTimKiem.TabIndex = 0;
            txbTimKiem.TextChanged += txbTimKiem_TextChanged;
            // 
            // grbThongTin
            // 
            grbThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            grbThongTin.BackColor = Color.Lavender;
            grbThongTin.Controls.Add(pictureBox5);
            grbThongTin.Controls.Add(label1);
            grbThongTin.Controls.Add(txtsl);
            grbThongTin.Controls.Add(pictureBox4);
            grbThongTin.Controls.Add(lbDiaChi);
            grbThongTin.Controls.Add(txbGia);
            grbThongTin.Controls.Add(cmbLH);
            grbThongTin.Controls.Add(pictureBox3);
            grbThongTin.Controls.Add(pictureBox2);
            grbThongTin.Controls.Add(pictureBox1);
            grbThongTin.Controls.Add(lbLH);
            grbThongTin.Controls.Add(lbMa);
            grbThongTin.Controls.Add(lbTen);
            grbThongTin.Controls.Add(txbTen);
            grbThongTin.Controls.Add(txbMa);
            grbThongTin.Font = new Font("Segoe UI", 10F);
            grbThongTin.Location = new Point(1141, 15);
            grbThongTin.Margin = new Padding(4);
            grbThongTin.Name = "grbThongTin";
            grbThongTin.Padding = new Padding(4);
            grbThongTin.Size = new Size(440, 632);
            grbThongTin.TabIndex = 6;
            grbThongTin.TabStop = false;
            grbThongTin.Text = "Thông tin";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(79, 426);
            pictureBox4.Margin = new Padding(4);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(70, 70);
            pictureBox4.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox4.TabIndex = 46;
            pictureBox4.TabStop = false;
            // 
            // lbDiaChi
            // 
            lbDiaChi.AutoSize = true;
            lbDiaChi.BackColor = Color.Transparent;
            lbDiaChi.ForeColor = Color.Maroon;
            lbDiaChi.Location = new Point(156, 415);
            lbDiaChi.Margin = new Padding(4, 0, 4, 0);
            lbDiaChi.Name = "lbDiaChi";
            lbDiaChi.Size = new Size(41, 28);
            lbDiaChi.TabIndex = 45;
            lbDiaChi.Text = "Giá";
            // 
            // txbGia
            // 
            txbGia.BackColor = SystemColors.Info;
            txbGia.Location = new Point(156, 445);
            txbGia.Margin = new Padding(4);
            txbGia.Name = "txbGia";
            txbGia.Size = new Size(244, 34);
            txbGia.TabIndex = 44;
            // 
            // cmbLH
            // 
            cmbLH.BackColor = SystemColors.Info;
            cmbLH.FormattingEnabled = true;
            cmbLH.Location = new Point(156, 142);
            cmbLH.Margin = new Padding(4);
            cmbLH.Name = "cmbLH";
            cmbLH.Size = new Size(244, 36);
            cmbLH.TabIndex = 38;
            cmbLH.SelectedIndexChanged += cmbLH_SelectedIndexChanged;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(79, 122);
            pictureBox3.Margin = new Padding(4);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(70, 70);
            pictureBox3.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox3.TabIndex = 37;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(79, 274);
            pictureBox2.Margin = new Padding(4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(70, 70);
            pictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox2.TabIndex = 36;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(79, 198);
            pictureBox1.Margin = new Padding(4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(70, 70);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 35;
            pictureBox1.TabStop = false;
            // 
            // lbLH
            // 
            lbLH.AutoSize = true;
            lbLH.BackColor = Color.Transparent;
            lbLH.ForeColor = Color.Maroon;
            lbLH.Location = new Point(156, 110);
            lbLH.Margin = new Padding(4, 0, 4, 0);
            lbLH.Name = "lbLH";
            lbLH.Size = new Size(126, 28);
            lbLH.TabIndex = 34;
            lbLH.Text = "Mã loại hàng";
            // 
            // lbMa
            // 
            lbMa.AutoSize = true;
            lbMa.BackColor = Color.Transparent;
            lbMa.ForeColor = Color.Maroon;
            lbMa.Location = new Point(156, 185);
            lbMa.Margin = new Padding(4, 0, 4, 0);
            lbMa.Name = "lbMa";
            lbMa.Size = new Size(128, 28);
            lbMa.TabIndex = 33;
            lbMa.Text = "Mã mặt hàng";
            // 
            // lbTen
            // 
            lbTen.AutoSize = true;
            lbTen.BackColor = Color.Transparent;
            lbTen.ForeColor = Color.Maroon;
            lbTen.Location = new Point(156, 259);
            lbTen.Margin = new Padding(4, 0, 4, 0);
            lbTen.Name = "lbTen";
            lbTen.Size = new Size(129, 28);
            lbTen.TabIndex = 32;
            lbTen.Text = "Tên mặt hàng";
            // 
            // txbTen
            // 
            txbTen.BackColor = SystemColors.Info;
            txbTen.Location = new Point(156, 291);
            txbTen.Margin = new Padding(4);
            txbTen.Name = "txbTen";
            txbTen.Size = new Size(244, 34);
            txbTen.TabIndex = 30;
            // 
            // txbMa
            // 
            txbMa.BackColor = SystemColors.Info;
            txbMa.Location = new Point(156, 218);
            txbMa.Margin = new Padding(4);
            txbMa.Name = "txbMa";
            txbMa.Size = new Size(244, 34);
            txbMa.TabIndex = 29;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnXoa.BackColor = Color.FromArgb(192, 255, 255);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = SystemColors.ActiveCaptionText;
            btnXoa.Location = new Point(1451, 655);
            btnXoa.Margin = new Padding(4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(129, 56);
            btnXoa.TabIndex = 12;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click_1;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSua.BackColor = Color.FromArgb(255, 192, 192);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = SystemColors.ActiveCaptionText;
            btnSua.Location = new Point(1297, 655);
            btnSua.Margin = new Padding(4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(129, 56);
            btnSua.TabIndex = 11;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click_1;
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnThem.BackColor = SystemColors.ActiveCaption;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = SystemColors.ActiveCaptionText;
            btnThem.Location = new Point(1140, 655);
            btnThem.Margin = new Padding(4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(129, 56);
            btnThem.TabIndex = 10;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(79, 350);
            pictureBox5.Margin = new Padding(4);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(70, 70);
            pictureBox5.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox5.TabIndex = 49;
            pictureBox5.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.Maroon;
            label1.Location = new Point(156, 337);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(92, 28);
            label1.TabIndex = 48;
            label1.Text = "Số lượng";
            // 
            // txtsl
            // 
            txtsl.BackColor = SystemColors.Info;
            txtsl.Location = new Point(156, 367);
            txtsl.Margin = new Padding(4);
            txtsl.Name = "txtsl";
            txtsl.Size = new Size(244, 34);
            txtsl.TabIndex = 47;
            // 
            // FormUpdateGoodsType
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1594, 726);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(dataGridViewMH);
            Controls.Add(grbTimKiem);
            Controls.Add(grbThongTin);
            Margin = new Padding(4);
            Name = "FormUpdateGoodsType";
            Text = "FormUpdateGoodsType";
            Load += FormUpdateGoodsType_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewMH).EndInit();
            grbTimKiem.ResumeLayout(false);
            grbTimKiem.PerformLayout();
            grbThongTin.ResumeLayout(false);
            grbThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewMH;
        private GroupBox grbTimKiem;
        private Button btnX;
        private TextBox txbTimKiem;
        private GroupBox grbThongTin;
        private ComboBox cmbLH;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Label lbLH;
        private Label lbMa;
        private Label lbTen;
        private TextBox txbTen;
        private TextBox txbMa;
        private PictureBox pictureBox4;
        private Label lbDiaChi;
        private TextBox txbGia;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private PictureBox pictureBox5;
        private Label label1;
        private TextBox txtsl;
    }
}