namespace DoAnNhom5
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            panel1 = new Panel();
            lbLogo = new Label();
            picDanhMuc = new PictureBox();
            plMenu = new Panel();
            btnDangXuat = new Button();
            plSubmenuBaoCao = new Panel();
            btnTheoHang = new Button();
            btnTheoThang = new Button();
            btnTheoKhacch = new Button();
            btnBaoCao = new Button();
            plSubmenuQLBH = new Panel();
            btnGiaoHang = new Button();
            btnLapPhieuNo = new Button();
            btnLapPhieuHen = new Button();
            btnLapHoaDon = new Button();
            btnQlyBanHang = new Button();
            plSubmenuDatNhan = new Panel();
            btnNhanHang = new Button();
            btnThanhToan = new Button();
            btnLapDonHang = new Button();
            btnNhanDatHang = new Button();
            plSubmenuDanhMuc = new Panel();
            btnCapNhatMatHang = new Button();
            btnCapNhatHang = new Button();
            btnCapNhatKhach = new Button();
            btnCapNhatNCC = new Button();
            btnDanhMuc = new Button();
            plChillForm = new Panel();
            pictureBox1 = new PictureBox();
            sidebarTranstion = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picDanhMuc).BeginInit();
            plMenu.SuspendLayout();
            plSubmenuBaoCao.SuspendLayout();
            plSubmenuQLBH.SuspendLayout();
            plSubmenuDatNhan.SuspendLayout();
            plSubmenuDanhMuc.SuspendLayout();
            plChillForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(lbLogo);
            panel1.Controls.Add(picDanhMuc);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(950, 42);
            panel1.TabIndex = 0;
            // 
            // lbLogo
            // 
            lbLogo.AutoSize = true;
            lbLogo.Font = new Font("Segoe UI", 10.2F);
            lbLogo.ForeColor = Color.Black;
            lbLogo.Location = new Point(52, 10);
            lbLogo.Name = "lbLogo";
            lbLogo.Size = new Size(235, 23);
            lbLogo.TabIndex = 2;
            lbLogo.Text = "CỬA HÀNG NƯỚC GIẢI KHÁT";
            // 
            // picDanhMuc
            // 
            picDanhMuc.Image = (Image)resources.GetObject("picDanhMuc.Image");
            picDanhMuc.Location = new Point(6, 5);
            picDanhMuc.Name = "picDanhMuc";
            picDanhMuc.Size = new Size(40, 33);
            picDanhMuc.SizeMode = PictureBoxSizeMode.CenterImage;
            picDanhMuc.TabIndex = 1;
            picDanhMuc.TabStop = false;
            picDanhMuc.Click += picDanhMuc_Click;
            // 
            // plMenu
            // 
            plMenu.AutoScroll = true;
            plMenu.BackColor = Color.FromArgb(11, 7, 17);
            plMenu.Controls.Add(btnDangXuat);
            plMenu.Controls.Add(plSubmenuBaoCao);
            plMenu.Controls.Add(btnBaoCao);
            plMenu.Controls.Add(plSubmenuQLBH);
            plMenu.Controls.Add(btnQlyBanHang);
            plMenu.Controls.Add(plSubmenuDatNhan);
            plMenu.Controls.Add(btnNhanDatHang);
            plMenu.Controls.Add(plSubmenuDanhMuc);
            plMenu.Controls.Add(btnDanhMuc);
            plMenu.Dock = DockStyle.Left;
            plMenu.Location = new Point(0, 42);
            plMenu.Name = "plMenu";
            plMenu.Size = new Size(250, 558);
            plMenu.TabIndex = 1;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Dock = DockStyle.Bottom;
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI", 10.2F);
            btnDangXuat.ForeColor = Color.Gainsboro;
            btnDangXuat.Image = (Image)resources.GetObject("btnDangXuat.Image");
            btnDangXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.Location = new Point(0, 765);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Padding = new Padding(10, 0, 0, 0);
            btnDangXuat.Size = new Size(229, 45);
            btnDangXuat.TabIndex = 9;
            btnDangXuat.Text = "    Đăng xuất";
            btnDangXuat.TextAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.UseVisualStyleBackColor = true;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // plSubmenuBaoCao
            // 
            plSubmenuBaoCao.BackColor = Color.FromArgb(35, 32, 39);
            plSubmenuBaoCao.Controls.Add(btnTheoHang);
            plSubmenuBaoCao.Controls.Add(btnTheoThang);
            plSubmenuBaoCao.Controls.Add(btnTheoKhacch);
            plSubmenuBaoCao.Dock = DockStyle.Top;
            plSubmenuBaoCao.Location = new Point(0, 638);
            plSubmenuBaoCao.Name = "plSubmenuBaoCao";
            plSubmenuBaoCao.Size = new Size(229, 127);
            plSubmenuBaoCao.TabIndex = 8;
            // 
            // btnTheoHang
            // 
            btnTheoHang.Dock = DockStyle.Top;
            btnTheoHang.FlatAppearance.BorderSize = 0;
            btnTheoHang.FlatStyle = FlatStyle.Flat;
            btnTheoHang.ForeColor = Color.LightGray;
            btnTheoHang.Image = (Image)resources.GetObject("btnTheoHang.Image");
            btnTheoHang.ImageAlign = ContentAlignment.MiddleLeft;
            btnTheoHang.Location = new Point(0, 80);
            btnTheoHang.Name = "btnTheoHang";
            btnTheoHang.Padding = new Padding(35, 0, 0, 0);
            btnTheoHang.Size = new Size(229, 40);
            btnTheoHang.TabIndex = 2;
            btnTheoHang.Text = "       Theo mặt hàng";
            btnTheoHang.TextAlign = ContentAlignment.MiddleLeft;
            btnTheoHang.UseVisualStyleBackColor = true;
            btnTheoHang.Click += btnTheoHang_Click;
            // 
            // btnTheoThang
            // 
            btnTheoThang.Dock = DockStyle.Top;
            btnTheoThang.FlatAppearance.BorderSize = 0;
            btnTheoThang.FlatStyle = FlatStyle.Flat;
            btnTheoThang.ForeColor = Color.LightGray;
            btnTheoThang.Image = (Image)resources.GetObject("btnTheoThang.Image");
            btnTheoThang.ImageAlign = ContentAlignment.MiddleLeft;
            btnTheoThang.Location = new Point(0, 40);
            btnTheoThang.Name = "btnTheoThang";
            btnTheoThang.Padding = new Padding(35, 0, 0, 0);
            btnTheoThang.Size = new Size(229, 40);
            btnTheoThang.TabIndex = 1;
            btnTheoThang.Text = "       Theo tháng";
            btnTheoThang.TextAlign = ContentAlignment.MiddleLeft;
            btnTheoThang.UseVisualStyleBackColor = true;
            btnTheoThang.Click += btnTheoThang_Click;
            // 
            // btnTheoKhacch
            // 
            btnTheoKhacch.Dock = DockStyle.Top;
            btnTheoKhacch.FlatAppearance.BorderSize = 0;
            btnTheoKhacch.FlatStyle = FlatStyle.Flat;
            btnTheoKhacch.ForeColor = Color.LightGray;
            btnTheoKhacch.Image = (Image)resources.GetObject("btnTheoKhacch.Image");
            btnTheoKhacch.ImageAlign = ContentAlignment.MiddleLeft;
            btnTheoKhacch.Location = new Point(0, 0);
            btnTheoKhacch.Name = "btnTheoKhacch";
            btnTheoKhacch.Padding = new Padding(35, 0, 0, 0);
            btnTheoKhacch.Size = new Size(229, 40);
            btnTheoKhacch.TabIndex = 0;
            btnTheoKhacch.Text = "       Theo khách hàng";
            btnTheoKhacch.TextAlign = ContentAlignment.MiddleLeft;
            btnTheoKhacch.UseVisualStyleBackColor = true;
            btnTheoKhacch.Click += btnTheoKhacch_Click;
            // 
            // btnBaoCao
            // 
            btnBaoCao.Dock = DockStyle.Top;
            btnBaoCao.FlatAppearance.BorderSize = 0;
            btnBaoCao.FlatStyle = FlatStyle.Flat;
            btnBaoCao.Font = new Font("Segoe UI", 10.2F);
            btnBaoCao.ForeColor = Color.Gainsboro;
            btnBaoCao.Image = (Image)resources.GetObject("btnBaoCao.Image");
            btnBaoCao.ImageAlign = ContentAlignment.MiddleLeft;
            btnBaoCao.Location = new Point(0, 593);
            btnBaoCao.Name = "btnBaoCao";
            btnBaoCao.Padding = new Padding(10, 0, 0, 0);
            btnBaoCao.Size = new Size(229, 45);
            btnBaoCao.TabIndex = 7;
            btnBaoCao.Text = "     Báo cáo thống kê";
            btnBaoCao.TextAlign = ContentAlignment.MiddleLeft;
            btnBaoCao.UseVisualStyleBackColor = true;
            btnBaoCao.Click += btnBaoCao_Click;
            // 
            // plSubmenuQLBH
            // 
            plSubmenuQLBH.BackColor = Color.FromArgb(35, 32, 39);
            plSubmenuQLBH.Controls.Add(btnGiaoHang);
            plSubmenuQLBH.Controls.Add(btnLapPhieuNo);
            plSubmenuQLBH.Controls.Add(btnLapPhieuHen);
            plSubmenuQLBH.Controls.Add(btnLapHoaDon);
            plSubmenuQLBH.Dock = DockStyle.Top;
            plSubmenuQLBH.Location = new Point(0, 428);
            plSubmenuQLBH.Name = "plSubmenuQLBH";
            plSubmenuQLBH.Size = new Size(229, 165);
            plSubmenuQLBH.TabIndex = 6;
            // 
            // btnGiaoHang
            // 
            btnGiaoHang.Dock = DockStyle.Top;
            btnGiaoHang.FlatAppearance.BorderSize = 0;
            btnGiaoHang.FlatStyle = FlatStyle.Flat;
            btnGiaoHang.ForeColor = Color.LightGray;
            btnGiaoHang.Image = (Image)resources.GetObject("btnGiaoHang.Image");
            btnGiaoHang.ImageAlign = ContentAlignment.MiddleLeft;
            btnGiaoHang.Location = new Point(0, 120);
            btnGiaoHang.Name = "btnGiaoHang";
            btnGiaoHang.Padding = new Padding(35, 0, 0, 0);
            btnGiaoHang.Size = new Size(229, 40);
            btnGiaoHang.TabIndex = 3;
            btnGiaoHang.Text = "       Giao hàng";
            btnGiaoHang.TextAlign = ContentAlignment.MiddleLeft;
            btnGiaoHang.UseVisualStyleBackColor = true;
            btnGiaoHang.Click += btnGiaoHang_Click;
            // 
            // btnLapPhieuNo
            // 
            btnLapPhieuNo.Dock = DockStyle.Top;
            btnLapPhieuNo.FlatAppearance.BorderSize = 0;
            btnLapPhieuNo.FlatStyle = FlatStyle.Flat;
            btnLapPhieuNo.ForeColor = Color.LightGray;
            btnLapPhieuNo.Image = (Image)resources.GetObject("btnLapPhieuNo.Image");
            btnLapPhieuNo.ImageAlign = ContentAlignment.MiddleLeft;
            btnLapPhieuNo.Location = new Point(0, 80);
            btnLapPhieuNo.Name = "btnLapPhieuNo";
            btnLapPhieuNo.Padding = new Padding(35, 0, 0, 0);
            btnLapPhieuNo.Size = new Size(229, 40);
            btnLapPhieuNo.TabIndex = 2;
            btnLapPhieuNo.Text = "       Lập phiếu ghi nợ";
            btnLapPhieuNo.TextAlign = ContentAlignment.MiddleLeft;
            btnLapPhieuNo.UseVisualStyleBackColor = true;
            btnLapPhieuNo.Click += btnLapPhieuNo_Click;
            // 
            // btnLapPhieuHen
            // 
            btnLapPhieuHen.Dock = DockStyle.Top;
            btnLapPhieuHen.FlatAppearance.BorderSize = 0;
            btnLapPhieuHen.FlatStyle = FlatStyle.Flat;
            btnLapPhieuHen.ForeColor = Color.LightGray;
            btnLapPhieuHen.Image = (Image)resources.GetObject("btnLapPhieuHen.Image");
            btnLapPhieuHen.ImageAlign = ContentAlignment.MiddleLeft;
            btnLapPhieuHen.Location = new Point(0, 40);
            btnLapPhieuHen.Name = "btnLapPhieuHen";
            btnLapPhieuHen.Padding = new Padding(35, 0, 0, 0);
            btnLapPhieuHen.Size = new Size(229, 40);
            btnLapPhieuHen.TabIndex = 1;
            btnLapPhieuHen.Text = "       Lập phiếu hẹn";
            btnLapPhieuHen.TextAlign = ContentAlignment.MiddleLeft;
            btnLapPhieuHen.UseVisualStyleBackColor = true;
            btnLapPhieuHen.Click += btnLapPhieuHen_Click;
            // 
            // btnLapHoaDon
            // 
            btnLapHoaDon.Dock = DockStyle.Top;
            btnLapHoaDon.FlatAppearance.BorderSize = 0;
            btnLapHoaDon.FlatStyle = FlatStyle.Flat;
            btnLapHoaDon.ForeColor = Color.LightGray;
            btnLapHoaDon.Image = (Image)resources.GetObject("btnLapHoaDon.Image");
            btnLapHoaDon.ImageAlign = ContentAlignment.MiddleLeft;
            btnLapHoaDon.Location = new Point(0, 0);
            btnLapHoaDon.Name = "btnLapHoaDon";
            btnLapHoaDon.Padding = new Padding(35, 0, 0, 0);
            btnLapHoaDon.Size = new Size(229, 40);
            btnLapHoaDon.TabIndex = 0;
            btnLapHoaDon.Text = "       Lập hóa đơn";
            btnLapHoaDon.TextAlign = ContentAlignment.MiddleLeft;
            btnLapHoaDon.UseVisualStyleBackColor = true;
            btnLapHoaDon.Click += btnLapHoaDon_Click;
            // 
            // btnQlyBanHang
            // 
            btnQlyBanHang.Dock = DockStyle.Top;
            btnQlyBanHang.FlatAppearance.BorderSize = 0;
            btnQlyBanHang.FlatStyle = FlatStyle.Flat;
            btnQlyBanHang.Font = new Font("Segoe UI", 10.2F);
            btnQlyBanHang.ForeColor = Color.Gainsboro;
            btnQlyBanHang.Image = (Image)resources.GetObject("btnQlyBanHang.Image");
            btnQlyBanHang.ImageAlign = ContentAlignment.MiddleLeft;
            btnQlyBanHang.Location = new Point(0, 383);
            btnQlyBanHang.Name = "btnQlyBanHang";
            btnQlyBanHang.Padding = new Padding(10, 0, 0, 0);
            btnQlyBanHang.Size = new Size(229, 45);
            btnQlyBanHang.TabIndex = 5;
            btnQlyBanHang.Text = "     Quản lý bán hàng";
            btnQlyBanHang.TextAlign = ContentAlignment.MiddleLeft;
            btnQlyBanHang.UseVisualStyleBackColor = true;
            btnQlyBanHang.Click += btnQlyBanHang_Click;
            // 
            // plSubmenuDatNhan
            // 
            plSubmenuDatNhan.BackColor = Color.FromArgb(35, 32, 39);
            plSubmenuDatNhan.Controls.Add(btnNhanHang);
            plSubmenuDatNhan.Controls.Add(btnThanhToan);
            plSubmenuDatNhan.Controls.Add(btnLapDonHang);
            plSubmenuDatNhan.Dock = DockStyle.Top;
            plSubmenuDatNhan.Location = new Point(0, 255);
            plSubmenuDatNhan.Name = "plSubmenuDatNhan";
            plSubmenuDatNhan.Size = new Size(229, 128);
            plSubmenuDatNhan.TabIndex = 4;
            // 
            // btnNhanHang
            // 
            btnNhanHang.Dock = DockStyle.Top;
            btnNhanHang.FlatAppearance.BorderSize = 0;
            btnNhanHang.FlatStyle = FlatStyle.Flat;
            btnNhanHang.ForeColor = Color.LightGray;
            btnNhanHang.Image = (Image)resources.GetObject("btnNhanHang.Image");
            btnNhanHang.ImageAlign = ContentAlignment.MiddleLeft;
            btnNhanHang.Location = new Point(0, 80);
            btnNhanHang.Name = "btnNhanHang";
            btnNhanHang.Padding = new Padding(35, 0, 0, 0);
            btnNhanHang.Size = new Size(229, 40);
            btnNhanHang.TabIndex = 2;
            btnNhanHang.Text = "       Nhận hàng";
            btnNhanHang.TextAlign = ContentAlignment.MiddleLeft;
            btnNhanHang.UseVisualStyleBackColor = true;
            btnNhanHang.Click += btnNhanHang_Click;
            // 
            // btnThanhToan
            // 
            btnThanhToan.Dock = DockStyle.Top;
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.ForeColor = Color.LightGray;
            btnThanhToan.Image = (Image)resources.GetObject("btnThanhToan.Image");
            btnThanhToan.ImageAlign = ContentAlignment.MiddleLeft;
            btnThanhToan.Location = new Point(0, 40);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Padding = new Padding(35, 0, 0, 0);
            btnThanhToan.Size = new Size(229, 40);
            btnThanhToan.TabIndex = 1;
            btnThanhToan.Text = "       Thanh toán";
            btnThanhToan.TextAlign = ContentAlignment.MiddleLeft;
            btnThanhToan.UseVisualStyleBackColor = true;
            btnThanhToan.Click += btnThanhToan_Click;
            // 
            // btnLapDonHang
            // 
            btnLapDonHang.Dock = DockStyle.Top;
            btnLapDonHang.FlatAppearance.BorderSize = 0;
            btnLapDonHang.FlatStyle = FlatStyle.Flat;
            btnLapDonHang.ForeColor = Color.LightGray;
            btnLapDonHang.Image = (Image)resources.GetObject("btnLapDonHang.Image");
            btnLapDonHang.ImageAlign = ContentAlignment.MiddleLeft;
            btnLapDonHang.Location = new Point(0, 0);
            btnLapDonHang.Name = "btnLapDonHang";
            btnLapDonHang.Padding = new Padding(35, 0, 0, 0);
            btnLapDonHang.Size = new Size(229, 40);
            btnLapDonHang.TabIndex = 0;
            btnLapDonHang.Text = "       Lập đơn hàng";
            btnLapDonHang.TextAlign = ContentAlignment.MiddleLeft;
            btnLapDonHang.UseVisualStyleBackColor = true;
            btnLapDonHang.Click += btnLapDonHang_Click;
            // 
            // btnNhanDatHang
            // 
            btnNhanDatHang.Dock = DockStyle.Top;
            btnNhanDatHang.FlatAppearance.BorderSize = 0;
            btnNhanDatHang.FlatStyle = FlatStyle.Flat;
            btnNhanDatHang.Font = new Font("Segoe UI", 10.2F);
            btnNhanDatHang.ForeColor = Color.Gainsboro;
            btnNhanDatHang.Image = (Image)resources.GetObject("btnNhanDatHang.Image");
            btnNhanDatHang.ImageAlign = ContentAlignment.MiddleLeft;
            btnNhanDatHang.Location = new Point(0, 210);
            btnNhanDatHang.Name = "btnNhanDatHang";
            btnNhanDatHang.Padding = new Padding(10, 0, 0, 0);
            btnNhanDatHang.Size = new Size(229, 45);
            btnNhanDatHang.TabIndex = 3;
            btnNhanDatHang.Text = "    Đặt và nhận hàng";
            btnNhanDatHang.TextAlign = ContentAlignment.MiddleLeft;
            btnNhanDatHang.UseVisualStyleBackColor = true;
            btnNhanDatHang.Click += btnNhanDatHang_Click;
            // 
            // plSubmenuDanhMuc
            // 
            plSubmenuDanhMuc.BackColor = Color.FromArgb(35, 32, 39);
            plSubmenuDanhMuc.Controls.Add(btnCapNhatMatHang);
            plSubmenuDanhMuc.Controls.Add(btnCapNhatHang);
            plSubmenuDanhMuc.Controls.Add(btnCapNhatKhach);
            plSubmenuDanhMuc.Controls.Add(btnCapNhatNCC);
            plSubmenuDanhMuc.Dock = DockStyle.Top;
            plSubmenuDanhMuc.Location = new Point(0, 45);
            plSubmenuDanhMuc.Name = "plSubmenuDanhMuc";
            plSubmenuDanhMuc.Size = new Size(229, 165);
            plSubmenuDanhMuc.TabIndex = 2;
            // 
            // btnCapNhatMatHang
            // 
            btnCapNhatMatHang.Dock = DockStyle.Top;
            btnCapNhatMatHang.FlatAppearance.BorderSize = 0;
            btnCapNhatMatHang.FlatStyle = FlatStyle.Flat;
            btnCapNhatMatHang.ForeColor = Color.LightGray;
            btnCapNhatMatHang.Image = (Image)resources.GetObject("btnCapNhatMatHang.Image");
            btnCapNhatMatHang.ImageAlign = ContentAlignment.MiddleLeft;
            btnCapNhatMatHang.Location = new Point(0, 120);
            btnCapNhatMatHang.Name = "btnCapNhatMatHang";
            btnCapNhatMatHang.Padding = new Padding(35, 0, 0, 0);
            btnCapNhatMatHang.Size = new Size(229, 40);
            btnCapNhatMatHang.TabIndex = 3;
            btnCapNhatMatHang.Text = "       Cập nhật mặt hàng";
            btnCapNhatMatHang.TextAlign = ContentAlignment.MiddleLeft;
            btnCapNhatMatHang.UseVisualStyleBackColor = true;
            btnCapNhatMatHang.Click += btnCapNhatMatHang_Click;
            // 
            // btnCapNhatHang
            // 
            btnCapNhatHang.Dock = DockStyle.Top;
            btnCapNhatHang.FlatAppearance.BorderSize = 0;
            btnCapNhatHang.FlatStyle = FlatStyle.Flat;
            btnCapNhatHang.ForeColor = Color.LightGray;
            btnCapNhatHang.Image = (Image)resources.GetObject("btnCapNhatHang.Image");
            btnCapNhatHang.ImageAlign = ContentAlignment.MiddleLeft;
            btnCapNhatHang.Location = new Point(0, 80);
            btnCapNhatHang.Name = "btnCapNhatHang";
            btnCapNhatHang.Padding = new Padding(35, 0, 0, 0);
            btnCapNhatHang.Size = new Size(229, 40);
            btnCapNhatHang.TabIndex = 2;
            btnCapNhatHang.Text = "       Cập nhật loại hàng";
            btnCapNhatHang.TextAlign = ContentAlignment.MiddleLeft;
            btnCapNhatHang.UseVisualStyleBackColor = true;
            btnCapNhatHang.Click += btnCapNhatHang_Click;
            // 
            // btnCapNhatKhach
            // 
            btnCapNhatKhach.Dock = DockStyle.Top;
            btnCapNhatKhach.FlatAppearance.BorderSize = 0;
            btnCapNhatKhach.FlatStyle = FlatStyle.Flat;
            btnCapNhatKhach.ForeColor = Color.LightGray;
            btnCapNhatKhach.Image = (Image)resources.GetObject("btnCapNhatKhach.Image");
            btnCapNhatKhach.ImageAlign = ContentAlignment.MiddleLeft;
            btnCapNhatKhach.Location = new Point(0, 40);
            btnCapNhatKhach.Name = "btnCapNhatKhach";
            btnCapNhatKhach.Padding = new Padding(35, 0, 0, 0);
            btnCapNhatKhach.Size = new Size(229, 40);
            btnCapNhatKhach.TabIndex = 1;
            btnCapNhatKhach.Text = "       Cập nhật khách hàng";
            btnCapNhatKhach.TextAlign = ContentAlignment.MiddleLeft;
            btnCapNhatKhach.UseVisualStyleBackColor = true;
            btnCapNhatKhach.Click += btnCapNhatKhach_Click;
            // 
            // btnCapNhatNCC
            // 
            btnCapNhatNCC.Dock = DockStyle.Top;
            btnCapNhatNCC.FlatAppearance.BorderSize = 0;
            btnCapNhatNCC.FlatStyle = FlatStyle.Flat;
            btnCapNhatNCC.ForeColor = Color.LightGray;
            btnCapNhatNCC.Image = (Image)resources.GetObject("btnCapNhatNCC.Image");
            btnCapNhatNCC.ImageAlign = ContentAlignment.MiddleLeft;
            btnCapNhatNCC.Location = new Point(0, 0);
            btnCapNhatNCC.Name = "btnCapNhatNCC";
            btnCapNhatNCC.Padding = new Padding(35, 0, 0, 0);
            btnCapNhatNCC.Size = new Size(229, 40);
            btnCapNhatNCC.TabIndex = 0;
            btnCapNhatNCC.Text = "       Cập nhật nhà cung cấp";
            btnCapNhatNCC.TextAlign = ContentAlignment.MiddleLeft;
            btnCapNhatNCC.UseVisualStyleBackColor = true;
            btnCapNhatNCC.Click += btnCapNhatNCC_Click;
            // 
            // btnDanhMuc
            // 
            btnDanhMuc.Dock = DockStyle.Top;
            btnDanhMuc.FlatAppearance.BorderSize = 0;
            btnDanhMuc.FlatStyle = FlatStyle.Flat;
            btnDanhMuc.Font = new Font("Segoe UI", 10.2F);
            btnDanhMuc.ForeColor = Color.Gainsboro;
            btnDanhMuc.Image = (Image)resources.GetObject("btnDanhMuc.Image");
            btnDanhMuc.ImageAlign = ContentAlignment.MiddleLeft;
            btnDanhMuc.Location = new Point(0, 0);
            btnDanhMuc.Name = "btnDanhMuc";
            btnDanhMuc.Padding = new Padding(10, 0, 0, 0);
            btnDanhMuc.Size = new Size(229, 45);
            btnDanhMuc.TabIndex = 0;
            btnDanhMuc.Text = "    Danh mục";
            btnDanhMuc.TextAlign = ContentAlignment.MiddleLeft;
            btnDanhMuc.UseVisualStyleBackColor = true;
            btnDanhMuc.Click += btnDanhMuc_Click;
            // 
            // plChillForm
            // 
            plChillForm.Controls.Add(pictureBox1);
            plChillForm.Dock = DockStyle.Fill;
            plChillForm.Location = new Point(250, 42);
            plChillForm.Name = "plChillForm";
            plChillForm.Size = new Size(700, 558);
            plChillForm.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(700, 558);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // sidebarTranstion
            // 
            sidebarTranstion.Interval = 10;
            sidebarTranstion.Tick += sidebarTranstion_Tick;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(950, 600);
            Controls.Add(plChillForm);
            Controls.Add(plMenu);
            Controls.Add(panel1);
            ForeColor = Color.LightGray;
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(950, 600);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormMain";
            WindowState = FormWindowState.Maximized;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picDanhMuc).EndInit();
            plMenu.ResumeLayout(false);
            plSubmenuBaoCao.ResumeLayout(false);
            plSubmenuQLBH.ResumeLayout(false);
            plSubmenuDatNhan.ResumeLayout(false);
            plSubmenuDanhMuc.ResumeLayout(false);
            plChillForm.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lbLogo;
        private PictureBox picDanhMuc;
        private Panel plMenu;
        private Panel plSubmenuDanhMuc;
        private Button btnDanhMuc;
        private Button btnCapNhatMatHang;
        private Button btnCapNhatHang;
        private Button btnCapNhatKhach;
        private Button btnCapNhatNCC;
        private Panel plSubmenuDatNhan;
        private Button btnNhanHang;
        private Button btnThanhToan;
        private Button btnLapDonHang;
        private Button btnNhanDatHang;
        private Panel plSubmenuBaoCao;
        private Button btnTheoHang;
        private Button btnTheoThang;
        private Button btnTheoKhacch;
        private Button btnBaoCao;
        private Panel plSubmenuQLBH;
        private Button btnGiaoHang;
        private Button btnLapPhieuNo;
        private Button btnLapPhieuHen;
        private Button btnLapHoaDon;
        private Button btnQlyBanHang;
        private Button btnDangXuat;
        private Panel plChillForm;
        private PictureBox pictureBox1;
        private System.Windows.Forms.Timer sidebarTranstion;
    }
}
