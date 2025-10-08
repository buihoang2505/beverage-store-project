namespace DoAnNhom5.FormsĐặt_và_nhận
{
    partial class FormNhanHang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormNhanHang));
            panel1 = new Panel();
            btnX = new Button();
            label1 = new Label();
            panel2 = new Panel();
            cbomdh = new ComboBox();
            label4 = new Label();
            txbMNH = new TextBox();
            lbMa = new Label();
            groupBox2 = new GroupBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            dataGridViewNH = new DataGridView();
            btnSua = new Button();
            btnThem = new Button();
            panel1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNH).BeginInit();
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
            label1.Size = new Size(254, 35);
            label1.TabIndex = 0;
            label1.Text = "PHIẾU NHẬN HÀNG";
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
            // cbomdh
            // 
            cbomdh.BackColor = SystemColors.Info;
            cbomdh.FormattingEnabled = true;
            cbomdh.Location = new Point(88, 247);
            cbomdh.Name = "cbomdh";
            cbomdh.Size = new Size(196, 28);
            cbomdh.TabIndex = 46;
            cbomdh.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.ForeColor = Color.Maroon;
            label4.Location = new Point(88, 224);
            label4.Name = "label4";
            label4.Size = new Size(134, 20);
            label4.TabIndex = 45;
            label4.Text = "Mã đơn hàng nhập";
            // 
            // txbMNH
            // 
            txbMNH.BackColor = SystemColors.Info;
            txbMNH.Location = new Point(88, 187);
            txbMNH.Name = "txbMNH";
            txbMNH.Size = new Size(196, 27);
            txbMNH.TabIndex = 39;
            // 
            // lbMa
            // 
            lbMa.AutoSize = true;
            lbMa.BackColor = Color.Transparent;
            lbMa.ForeColor = Color.Maroon;
            lbMa.Location = new Point(88, 164);
            lbMa.Name = "lbMa";
            lbMa.Size = new Size(144, 20);
            lbMa.TabIndex = 42;
            lbMa.Text = "Mã phiếu nhận hàng";
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            groupBox2.BackColor = Color.PowderBlue;
            groupBox2.Controls.Add(cbomdh);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(txbMNH);
            groupBox2.Controls.Add(pictureBox2);
            groupBox2.Controls.Add(lbMa);
            groupBox2.Controls.Add(pictureBox1);
            groupBox2.Location = new Point(854, 62);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(421, 412);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chung";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(26, 224);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(56, 56);
            pictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox2.TabIndex = 19;
            pictureBox2.TabStop = false;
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
            // dataGridViewNH
            // 
            dataGridViewNH.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewNH.BackgroundColor = Color.LavenderBlush;
            dataGridViewNH.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNH.Location = new Point(0, 62);
            dataGridViewNH.Name = "dataGridViewNH";
            dataGridViewNH.ReadOnly = true;
            dataGridViewNH.RowHeadersWidth = 51;
            dataGridViewNH.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewNH.Size = new Size(848, 463);
            dataGridViewNH.TabIndex = 11;
            dataGridViewNH.CellContentClick += dataGridViewNH_CellContentClick;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSua.BackColor = Color.FromArgb(255, 192, 192);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = SystemColors.ActiveCaptionText;
            btnSua.Location = new Point(1070, 480);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(205, 45);
            btnSua.TabIndex = 14;
            btnSua.Text = "In biên nhận";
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
            btnThem.Size = new Size(210, 45);
            btnThem.TabIndex = 13;
            btnThem.Text = "Nhận hàng";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // FormNhanHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1275, 581);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(dataGridViewNH);
            Controls.Add(groupBox2);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormNhanHang";
            Text = "FormNhanHang";
            Load += FormNhanHang_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNH).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnX;
        private Label label1;
        private Panel panel2;
        private ComboBox cmbLH;
        private Label lbLH;
        private TextBox txbMNH;
        private Label lbMa;
        private GroupBox groupBox2;
        private DataGridView dataGridViewNH;
        private ComboBox cbomdh;
        private Label label4;
        private Button btnSua;
        private Button btnThem;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
    }
}