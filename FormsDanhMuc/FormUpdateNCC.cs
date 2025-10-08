using DoAnNhom5.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnNhom5.FormsDanhMuc
{
    public partial class FormUpdateNCC : Form
    {
        public FormUpdateNCC()
        {
            InitializeComponent();
        }
        private void btnX_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        ModifyTSX modify = new ModifyTSX();
        QuanLyNCC quanLyNCC;
        private void FormUpdateNCC_Load(object sender, EventArgs e)
        {
            try
            {
                dataGridViewNCC.DataSource = modify.Table("Select * from CapNhatNhaCungCap");
                dataGridViewNCC.Columns[0].HeaderText = "Mã nhà cung cấp";
                dataGridViewNCC.Columns[1].HeaderText = "Tên nhà cung cấp";
                dataGridViewNCC.Columns[2].HeaderText = "Địa chỉ";
                dataGridViewNCC.Columns[3].HeaderText = "Số điện thoại";
                dataGridViewNCC.Columns[4].HeaderText = "Số tài khoản";
                dataGridViewNCC.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            DeleteTextBoxes();
        }
        private bool CheckTextBoxes()
        {
            if (txbMa.Text == "")
            {
                MessageBox.Show("Mời bạn nhập mã NCC");
                return false;
            }
            if (txbTen.Text == "")
            {
                MessageBox.Show("Mời bạn nhập tên NCC");
                return false;
            }
            if (txbDiaChi.Text == "")
            {
                MessageBox.Show("Mời bạn nhập địa chỉ NCC");
                return false;
            }
            if (txbSDT.Text == "")
            {
                MessageBox.Show("Mời bạn nhập SDT NCC");
                return false;
            }
            if (txbSTK.Text == "")
            {
                MessageBox.Show("Mời bạn nhập STK NCC");
                return false;
            }
            return true;
        }
        private void DeleteTextBoxes()
        {
            txbMa.Text = "";
            txbTen.Text = "";
            txbDiaChi.Text = "";
            txbSDT.Text = "";
            txbSTK.Text = "";
        }
        private void GetValuesTextBoxes()
        {
            string maNCC = txbMa.Text;
            string tenNCC = txbTen.Text;
            string diaChi = txbDiaChi.Text;
            string soDT = txbSDT.Text;
            string soTK = txbSTK.Text;
            quanLyNCC = new QuanLyNCC(maNCC, tenNCC, diaChi, soDT, soTK);
        }
        private void dataGridViewNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txbMa.Text = dataGridViewNCC.SelectedRows[0].Cells[0].Value.ToString();//maNCC
            txbTen.Text = dataGridViewNCC.SelectedRows[0].Cells[1].Value.ToString();//tenNCC
            txbDiaChi.Text = dataGridViewNCC.SelectedRows[0].Cells[2].Value.ToString();//diachi    
            txbSDT.Text = dataGridViewNCC.SelectedRows[0].Cells[3].Value.ToString();//SDT
            txbSTK.Text = dataGridViewNCC.SelectedRows[0].Cells[4].Value.ToString();//STK
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (CheckTextBoxes())
            {
                GetValuesTextBoxes();
                string query = "INSERT INTO CapNhatNhaCungCap (MaNCC, TenNCC, DiaChiNCC, SdtNCC, StkNCC) VALUES ('" + quanLyNCC.MaNCC + "', N'" + quanLyNCC.TenNCC + "','" + quanLyNCC.DiaChi + "', '" + quanLyNCC.SoDT + "','" + quanLyNCC.SoTK + "')";
                try
                {
                    if (MessageBox.Show("Bạn có muốn thêm vào không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        modify.Command(query);
                        MessageBox.Show("Thêm thành công!");
                        FormUpdateNCC_Load(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error add: " + ex.Message);
                }
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (CheckTextBoxes())
            {
                GetValuesTextBoxes();
                string query = "UPDATE CapNhatNhaCungCap SET TenNCC = '" + quanLyNCC.TenNCC + "', SdtNCC ='" + quanLyNCC.SoDT + "', StkNCC = '" + quanLyNCC.SoTK + "' WHERE MaNCC = '" + quanLyNCC.MaNCC + "'";
                try
                {
                    if (MessageBox.Show("Bạn có muốn sửa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        modify.Command(query);
                        MessageBox.Show("Sửa thành công!");
                        FormUpdateNCC_Load(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi sửa: " + ex.Message);
                }
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridViewNCC.SelectedRows.Count == 1)
            {
                string choose = dataGridViewNCC.SelectedRows[0].Cells[0].Value.ToString();
                string query = "DELETE FROM CapNhatNhaCungCap WHERE MaNCC = '" + choose + "'";
                try
                {
                    if (MessageBox.Show("Bạn có muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        modify.Command(query);
                        MessageBox.Show("Xóa thành công!");
                        FormUpdateNCC_Load(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error add: " + ex.Message);
                }
            }
        }
        private void txbTimKiem_TextChanged(object sender, EventArgs e)
        {
            string name = txbTimKiem.Text.Trim();
            if (txbTimKiem.Text == "")
            {
                FormUpdateNCC_Load(sender, e);
            }
            else
            {
                string query = "Select * from CapNhatNhaCungCap where " +
                                   "MaNCC like '%" + name + "%' OR " +
                                   "TenNCC like '%" + name + "%' OR " +
                                   "DiaChiNCC like '%" + name + "%' OR " +
                                   "SdtNCC like '%" + name + "%' OR " +
                                   "StkNCC like '%" + name + "%'";
                dataGridViewNCC.DataSource = modify.Table(query);
            }
        }
    }
}
