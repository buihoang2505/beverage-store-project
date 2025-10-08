namespace DoAnNhom5.FormsDanhMuc
{
    partial class FormUpdateGoods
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormUpdateGoods));
            dataGridViewLH = new DataGridView();
            btnXoa = new Button();
            grbTimKiem = new GroupBox();
            btnX = new Button();
            txbTimKiem = new TextBox();
            btnSua = new Button();
            btnThem = new Button();
            grbThongTin = new GroupBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            lbMa = new Label();
            lbTen = new Label();
            txbTen = new TextBox();
            txbMa = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLH).BeginInit();
            grbTimKiem.SuspendLayout();
            grbThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewLH
            // 
            dataGridViewLH.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewLH.BackgroundColor = Color.Lavender;
            dataGridViewLH.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLH.Location = new Point(12, 125);
            dataGridViewLH.Margin = new Padding(4, 4, 4, 4);
            dataGridViewLH.Name = "dataGridViewLH";
            dataGridViewLH.ReadOnly = true;
            dataGridViewLH.RowHeadersWidth = 51;
            dataGridViewLH.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewLH.Size = new Size(1112, 586);
            dataGridViewLH.TabIndex = 9;
            dataGridViewLH.CellClick += dataGridViewNCC_CellClick;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnXoa.BackColor = Color.FromArgb(192, 255, 255);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = SystemColors.ActiveCaptionText;
            btnXoa.Location = new Point(1452, 655);
            btnXoa.Margin = new Padding(4, 4, 4, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(129, 56);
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
            grbTimKiem.Location = new Point(12, 15);
            grbTimKiem.Margin = new Padding(4, 4, 4, 4);
            grbTimKiem.Name = "grbTimKiem";
            grbTimKiem.Padding = new Padding(4, 4, 4, 4);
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
            btnX.Margin = new Padding(4, 4, 4, 4);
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
            txbTimKiem.Margin = new Padding(4, 4, 4, 4);
            txbTimKiem.Name = "txbTimKiem";
            txbTimKiem.Size = new Size(343, 34);
            txbTimKiem.TabIndex = 0;
            txbTimKiem.TextChanged += txbTimKiem_TextChanged;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSua.BackColor = Color.FromArgb(255, 192, 192);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = SystemColors.ActiveCaptionText;
            btnSua.Location = new Point(1298, 655);
            btnSua.Margin = new Padding(4, 4, 4, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(129, 56);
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
            btnThem.Location = new Point(1141, 655);
            btnThem.Margin = new Padding(4, 4, 4, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(129, 56);
            btnThem.TabIndex = 4;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // grbThongTin
            // 
            grbThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            grbThongTin.BackColor = Color.Lavender;
            grbThongTin.Controls.Add(pictureBox2);
            grbThongTin.Controls.Add(pictureBox1);
            grbThongTin.Controls.Add(lbMa);
            grbThongTin.Controls.Add(lbTen);
            grbThongTin.Controls.Add(txbTen);
            grbThongTin.Controls.Add(txbMa);
            grbThongTin.Font = new Font("Segoe UI", 10F);
            grbThongTin.Location = new Point(1141, 15);
            grbThongTin.Margin = new Padding(4, 4, 4, 4);
            grbThongTin.Name = "grbThongTin";
            grbThongTin.Padding = new Padding(4, 4, 4, 4);
            grbThongTin.Size = new Size(440, 632);
            grbThongTin.TabIndex = 6;
            grbThongTin.TabStop = false;
            grbThongTin.Text = "Thông tin";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(79, 199);
            pictureBox2.Margin = new Padding(4, 4, 4, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(70, 70);
            pictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox2.TabIndex = 42;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(79, 124);
            pictureBox1.Margin = new Padding(4, 4, 4, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(70, 70);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 41;
            pictureBox1.TabStop = false;
            // 
            // lbMa
            // 
            lbMa.AutoSize = true;
            lbMa.BackColor = Color.Transparent;
            lbMa.ForeColor = Color.Maroon;
            lbMa.Location = new Point(156, 110);
            lbMa.Margin = new Padding(4, 0, 4, 0);
            lbMa.Name = "lbMa";
            lbMa.Size = new Size(126, 28);
            lbMa.TabIndex = 37;
            lbMa.Text = "Mã loại hàng";
            // 
            // lbTen
            // 
            lbTen.AutoSize = true;
            lbTen.BackColor = Color.Transparent;
            lbTen.ForeColor = Color.Maroon;
            lbTen.Location = new Point(156, 184);
            lbTen.Margin = new Padding(4, 0, 4, 0);
            lbTen.Name = "lbTen";
            lbTen.Size = new Size(127, 28);
            lbTen.TabIndex = 36;
            lbTen.Text = "Tên loại hàng";
            // 
            // txbTen
            // 
            txbTen.BackColor = SystemColors.Info;
            txbTen.Location = new Point(156, 216);
            txbTen.Margin = new Padding(4, 4, 4, 4);
            txbTen.Name = "txbTen";
            txbTen.Size = new Size(244, 34);
            txbTen.TabIndex = 32;
            // 
            // txbMa
            // 
            txbMa.BackColor = SystemColors.Info;
            txbMa.Location = new Point(156, 142);
            txbMa.Margin = new Padding(4, 4, 4, 4);
            txbMa.Name = "txbMa";
            txbMa.Size = new Size(244, 34);
            txbMa.TabIndex = 31;
            // 
            // FormUpdateGoods
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1594, 726);
            Controls.Add(dataGridViewLH);
            Controls.Add(btnXoa);
            Controls.Add(grbTimKiem);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(grbThongTin);
            Margin = new Padding(4, 4, 4, 4);
            Name = "FormUpdateGoods";
            Text = "FormUpdateGoods";
            Load += FormUpdateGoods_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewLH).EndInit();
            grbTimKiem.ResumeLayout(false);
            grbTimKiem.PerformLayout();
            grbThongTin.ResumeLayout(false);
            grbThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewLH;
        private Button btnXoa;
        private GroupBox grbTimKiem;
        private Button btnX;
        private TextBox txbTimKiem;
        private Button btnSua;
        private Button btnThem;
        private GroupBox grbThongTin;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Label lbSLM;
        private Label lbSDT;
        private Label lbMa;
        private Label lbTen;
        private TextBox txbSLM;
        private TextBox txbSDT;
        private TextBox txbTen;
        private TextBox txbMa;
    }
}