namespace DoAnNhom5.FormsĐặt_và_nhận
{
    partial class FormThanhToan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormThanhToan));
            panel1 = new Panel();
            btnX = new Button();
            label1 = new Label();
            panel2 = new Panel();
            groupBox1 = new GroupBox();
            cbomdh = new ComboBox();
            lbLH = new Label();
            txbptt = new TextBox();
            lbMa = new Label();
            groupBox2 = new GroupBox();
            label2 = new Label();
            pictureBox2 = new PictureBox();
            txbTen = new TextBox();
            txtmncc = new TextBox();
            pictureBox5 = new PictureBox();
            lbSTK = new Label();
            txbSTK = new TextBox();
            pictureBox1 = new PictureBox();
            label6 = new Label();
            dataGridViewTT = new DataGridView();
            btnSua = new Button();
            btnThem = new Button();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTT).BeginInit();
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
            label1.Size = new Size(264, 35);
            label1.TabIndex = 0;
            label1.Text = "PHIẾU THANH TOÁN";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            panel2.BackColor = Color.PowderBlue;
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 532);
            panel2.Name = "panel2";
            panel2.Size = new Size(1275, 49);
            panel2.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.BackColor = Color.PowderBlue;
            groupBox1.Controls.Add(cbomdh);
            groupBox1.Controls.Add(lbLH);
            groupBox1.Controls.Add(txbptt);
            groupBox1.Controls.Add(lbMa);
            groupBox1.Location = new Point(0, 61);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(848, 154);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin các mặt hàng";
            // 
            // cbomdh
            // 
            cbomdh.BackColor = SystemColors.Info;
            cbomdh.FormattingEnabled = true;
            cbomdh.Location = new Point(255, 47);
            cbomdh.Margin = new Padding(2);
            cbomdh.Name = "cbomdh";
            cbomdh.Size = new Size(193, 28);
            cbomdh.TabIndex = 44;
            cbomdh.SelectedIndexChanged += cbomdh_SelectedIndexChanged;
            // 
            // lbLH
            // 
            lbLH.AutoSize = true;
            lbLH.BackColor = Color.Transparent;
            lbLH.ForeColor = Color.Maroon;
            lbLH.Location = new Point(7, 24);
            lbLH.Name = "lbLH";
            lbLH.Size = new Size(146, 20);
            lbLH.TabIndex = 43;
            lbLH.Text = "Mã phiếu thanh toán";
            // 
            // txbptt
            // 
            txbptt.BackColor = SystemColors.Info;
            txbptt.Location = new Point(10, 47);
            txbptt.Name = "txbptt";
            txbptt.Size = new Size(196, 27);
            txbptt.TabIndex = 39;
            // 
            // lbMa
            // 
            lbMa.AutoSize = true;
            lbMa.BackColor = Color.Transparent;
            lbMa.ForeColor = Color.Maroon;
            lbMa.Location = new Point(255, 24);
            lbMa.Name = "lbMa";
            lbMa.Size = new Size(101, 20);
            lbMa.TabIndex = 42;
            lbMa.Text = " Mã đơn hàng";
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            groupBox2.BackColor = Color.PowderBlue;
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(pictureBox2);
            groupBox2.Controls.Add(txbTen);
            groupBox2.Controls.Add(txtmncc);
            groupBox2.Controls.Add(pictureBox5);
            groupBox2.Controls.Add(lbSTK);
            groupBox2.Controls.Add(txbSTK);
            groupBox2.Controls.Add(pictureBox1);
            groupBox2.Controls.Add(label6);
            groupBox2.Location = new Point(854, 61);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(421, 413);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chung";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.ForeColor = Color.Maroon;
            label2.Location = new Point(88, 224);
            label2.Name = "label2";
            label2.Size = new Size(65, 20);
            label2.TabIndex = 52;
            label2.Text = "Tên NCC";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(26, 226);
            pictureBox2.Margin = new Padding(2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(56, 57);
            pictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox2.TabIndex = 51;
            pictureBox2.TabStop = false;
            // 
            // txbTen
            // 
            txbTen.BackColor = SystemColors.Info;
            txbTen.Location = new Point(88, 246);
            txbTen.Margin = new Padding(2);
            txbTen.Name = "txbTen";
            txbTen.Size = new Size(158, 27);
            txbTen.TabIndex = 50;
            // 
            // txtmncc
            // 
            txtmncc.BackColor = SystemColors.Info;
            txtmncc.Location = new Point(88, 186);
            txtmncc.Name = "txtmncc";
            txtmncc.Size = new Size(196, 27);
            txtmncc.TabIndex = 49;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(26, 288);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(56, 56);
            pictureBox5.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox5.TabIndex = 48;
            pictureBox5.TabStop = false;
            // 
            // lbSTK
            // 
            lbSTK.AutoSize = true;
            lbSTK.BackColor = Color.Transparent;
            lbSTK.ForeColor = Color.Maroon;
            lbSTK.Location = new Point(88, 278);
            lbSTK.Name = "lbSTK";
            lbSTK.Size = new Size(50, 20);
            lbSTK.TabIndex = 47;
            lbSTK.Text = "Số TK:";
            // 
            // txbSTK
            // 
            txbSTK.BackColor = SystemColors.Info;
            txbSTK.Location = new Point(88, 304);
            txbSTK.Name = "txbSTK";
            txbSTK.Size = new Size(196, 27);
            txbSTK.TabIndex = 46;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(26, 164);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(56, 56);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 18;
            pictureBox1.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.ForeColor = Color.Maroon;
            label6.Location = new Point(87, 160);
            label6.Name = "label6";
            label6.Size = new Size(63, 20);
            label6.TabIndex = 15;
            label6.Text = "Mã NCC";
            // 
            // dataGridViewTT
            // 
            dataGridViewTT.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewTT.BackgroundColor = Color.LavenderBlush;
            dataGridViewTT.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTT.Location = new Point(0, 221);
            dataGridViewTT.Name = "dataGridViewTT";
            dataGridViewTT.ReadOnly = true;
            dataGridViewTT.RowHeadersWidth = 51;
            dataGridViewTT.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewTT.Size = new Size(848, 304);
            dataGridViewTT.TabIndex = 11;
            dataGridViewTT.CellContentClick += dataGridViewTT_CellContentClick;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSua.BackColor = Color.FromArgb(255, 192, 192);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = SystemColors.ActiveCaptionText;
            btnSua.Location = new Point(1077, 480);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(198, 45);
            btnSua.TabIndex = 14;
            btnSua.Text = "In hóa đơn thanh toán";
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
            btnThem.Size = new Size(217, 45);
            btnThem.TabIndex = 13;
            btnThem.Text = "Lập phiếu thanh toán";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // FormThanhToan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1275, 581);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(dataGridViewTT);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormThanhToan";
            Text = "FormThanhToan";
            Load += FormThanhToan_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTT).EndInit();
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
        private TextBox txbTenMH;
        private ComboBox cmbLH;
        private Label lbLH;
        private TextBox txbptt;
        private Label lbMa;
        private GroupBox groupBox2;
        private PictureBox pictureBox1;
        private Label label6;
        private DataGridView dataGridViewTT;
        private PictureBox pictureBox5;
        private Label lbSTK;
        private TextBox txbSTK;
        private ComboBox cbomdh;
        private Button btnSua;
        private Button btnThem;
        private TextBox txtmncc;
        private PictureBox pictureBox2;
        private TextBox txbTen;
    }
}