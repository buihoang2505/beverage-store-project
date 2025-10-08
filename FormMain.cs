namespace DoAnNhom5
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            customizeDesing();
            sidebarTranstion.Tick += sidebarTranstion_Tick;
            sidebarExpand = true;
        }
        private void customizeDesing()
        {
            plSubmenuDanhMuc.Visible = false;
            plSubmenuDatNhan.Visible = false;
            plSubmenuQLBH.Visible = false;
            plSubmenuBaoCao.Visible = false;
        }
        private void hideSubmenu()
        {
            if (plSubmenuDanhMuc.Visible == true)
                plSubmenuDanhMuc.Visible = false;
            if (plSubmenuDatNhan.Visible == true)
                plSubmenuDatNhan.Visible = false;
            if (plSubmenuQLBH.Visible == true)
                plSubmenuQLBH.Visible = false;
            if (plSubmenuBaoCao.Visible == true)
                plSubmenuBaoCao.Visible = false;
        }
        private void showSubmenu(Panel submenu)
        {
            if (submenu.Visible == false)
            {
                hideSubmenu();
                submenu.Visible = true;
            }
            else
                submenu.Visible = false;
        }

        private void btnDanhMuc_Click(object sender, EventArgs e)
        {
            showSubmenu(plSubmenuDanhMuc);
        }

        private void btnCapNhatNCC_Click(object sender, EventArgs e)
        {
            openChillForm(new FormsDanhMuc.FormUpdateNCC());
            hideSubmenu();
        }

        private void btnCapNhatKhach_Click(object sender, EventArgs e)
        {
            openChillForm(new FormsDanhMuc.FormUpdateKH());
            hideSubmenu();
        }

        private void btnCapNhatHang_Click(object sender, EventArgs e)
        {
            openChillForm(new FormsDanhMuc.FormUpdateGoods());
            hideSubmenu();
        }

        private void btnCapNhatMatHang_Click(object sender, EventArgs e)
        {
            openChillForm(new FormsDanhMuc.FormUpdateGoodsType());
            hideSubmenu();
        }

        private void btnNhanDatHang_Click(object sender, EventArgs e)
        {
            showSubmenu(plSubmenuDatNhan);
        }

        private void btnLapDonHang_Click(object sender, EventArgs e)
        {
            openChillForm(new FormsĐặt_và_nhận.FormLapDonHang());
            hideSubmenu();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            openChillForm(new FormsĐặt_và_nhận.FormThanhToan());
            hideSubmenu();
        }

        private void btnNhanHang_Click(object sender, EventArgs e)
        {
            openChillForm(new FormsĐặt_và_nhận.FormNhanHang());
            hideSubmenu();
        }

        private void btnQlyBanHang_Click(object sender, EventArgs e)
        {
            showSubmenu(plSubmenuQLBH);
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            openChillForm(new FormsQLyBanHang.FormLapHoaDon());
            hideSubmenu();
        }

        private void btnLapPhieuHen_Click(object sender, EventArgs e)
        {
            openChillForm(new FormsQLyBanHang.FormPhieuHen());
            hideSubmenu();
        }

        private void btnLapPhieuNo_Click(object sender, EventArgs e)
        {
            openChillForm(new FormsQLyBanHang.FormLapPhieuGhiNo());
            hideSubmenu();
        }

        private void btnGiaoHang_Click(object sender, EventArgs e)
        {
            openChillForm(new FormsQLyBanHang.FormGiaoHang());
            hideSubmenu();
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            showSubmenu(plSubmenuBaoCao);
        }

        private void btnTheoKhacch_Click(object sender, EventArgs e)
        {
            openChillForm(new FormsBaoCaoThongKe.FormTKTheoKhachHang());
            hideSubmenu();
        }

        private void btnTheoThang_Click(object sender, EventArgs e)
        {
            openChillForm(new FormsBaoCaoThongKe.FormTKTheoThang());
            hideSubmenu();
        }

        private void btnTheoHang_Click(object sender, EventArgs e)
        {
           openChillForm(new FormsBaoCaoThongKe.FormTheoMatHang());
            hideSubmenu();
        }
        private Form activeForm = null;
        private void openChillForm(Form chillForm)
        {
            if (activeForm != null)
                activeForm.Close();
            activeForm = chillForm;
            chillForm.TopLevel = false;
            chillForm.FormBorderStyle = FormBorderStyle.None;
            chillForm.Dock = DockStyle.Fill;
            plChillForm.Controls.Add(chillForm);
            plChillForm.Tag = chillForm;
            chillForm.BringToFront();
            chillForm.Show();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                this.Hide();
                FormLogin login = new FormLogin();
                login.ShowDialog();
            }
        }
        bool sidebarExpand = true;
        private void sidebarTranstion_Tick(object sender, EventArgs e)
        {
            if (sidebarExpand)
            {
                plMenu.Width -= 10;
                if (plMenu.Width <= 46)
                {
                    sidebarExpand = false;
                    sidebarTranstion.Stop();
                }
                else
                {
                    plMenu.Width += 10;
                    if (plMenu.Width >= 250)
                    {
                        sidebarExpand = true;
                        sidebarTranstion.Stop();
                    }
                }
            }
        }

        private void picDanhMuc_Click(object sender, EventArgs e)
        {
            sidebarTranstion.Start();
        }
    }
}
