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
    public partial class FormUpdateKH : Form
    {
        public FormUpdateKH()
        {
            InitializeComponent();
        }
        ModifyTSX modify = new ModifyTSX();
        QuanLyKH quanlyKH = new QuanLyKH();
        private void btnX_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormUpdateKH_Load(object sender, EventArgs e)
        {
            try
            {
              
                dataGridViewKH.DataSource = modify.Table("Select * from Khachhang");
                dataGridViewKH.Columns[0].HeaderText = "Mã khách hàng";
                dataGridViewKH.Columns[1].HeaderText = "Tên khách hàng";
                dataGridViewKH.Columns[2].HeaderText = "Địa chỉ";
                dataGridViewKH.Columns[3].HeaderText = "Số điện thoại";
                dataGridViewKH.Columns[4].HeaderText = "Số lần mua";
                dataGridViewKH.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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
                MessageBox.Show("Mời bạn nhập tên KH");
                return false;
            }
            if (txbDiaChi.Text == "")
            {
                MessageBox.Show("Mời bạn nhập địa chỉ KH");
                return false;
            }
            if (txbSDT.Text == "")
            {
                MessageBox.Show("Mời bạn nhập SDT KH");
                return false;
            }
            if (txbSLM.Text == "")
            {
                MessageBox.Show("Mời bạn nhập lần mua");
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
            txbSLM.Text = "";
        }
        private void GetValuesTextBoxes()
        {
            string maKH = txbMa.Text;
            string tenKH = txbTen.Text;
            string diaChi = txbDiaChi.Text;
            string soDT = txbSDT.Text;
            string soLanMua = txbSLM.Text;
            quanlyKH = new QuanLyKH(maKH, tenKH, diaChi, soDT, soLanMua);
        }
        private void dataGridViewKH_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txbMa.Text = dataGridViewKH.SelectedRows[0].Cells[0].Value.ToString();//maNCC
            txbTen.Text = dataGridViewKH.SelectedRows[0].Cells[1].Value.ToString();//tenNCC
            txbDiaChi.Text = dataGridViewKH.SelectedRows[0].Cells[2].Value.ToString();//diachi    
            txbSDT.Text = dataGridViewKH.SelectedRows[0].Cells[3].Value.ToString();//SDT
            txbSLM.Text = dataGridViewKH.SelectedRows[0].Cells[4].Value.ToString();//STK
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (CheckTextBoxes())
            {
                GetValuesTextBoxes();
                string query = "INSERT INTO Khachhang VALUES ('" + quanlyKH.MaKH + "', N'" + quanlyKH.TenKH + "','" + quanlyKH.DiaChi + "', '" + quanlyKH.SoDT + "','" + quanlyKH.SoLanMua + "')";
                try
                {
                    if (MessageBox.Show("Bạn có muốn thêm vào không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        modify.Command(query);
                        MessageBox.Show("Thêm thành công!");
                        FormUpdateKH_Load(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thêm: " + ex.Message);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (CheckTextBoxes())
            {
                GetValuesTextBoxes();
                string query = "UPDATE Khachhang SET TenKH = '" + quanlyKH.TenKH + "',Diachi=N'"+txbDiaChi.Text+"', SDT ='" + quanlyKH.SoDT + "', Solanmua = '" + quanlyKH.SoLanMua + "' WHERE MaKH = '" + quanlyKH.MaKH + "'";
                try
                {
                    if (MessageBox.Show("Bạn có muốn sửa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        modify.Command(query);
                        MessageBox.Show("Sửa thành công!");
                        FormUpdateKH_Load(sender, e);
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
            if (dataGridViewKH.SelectedRows.Count == 1)
            {
                string choose = dataGridViewKH.SelectedRows[0].Cells[0].Value.ToString();
                string query = "DELETE FROM CapNhatKhachHang WHERE MaKH = '" + choose + "'";
                try
                {
                    if (MessageBox.Show("Bạn có muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        modify.Command(query);
                        MessageBox.Show("Xóa thành công!");
                        FormUpdateKH_Load(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message);
                }
            }
        }

        private void txbTimKiem_TextChanged(object sender, EventArgs e)
        {
            string name = txbTimKiem.Text.Trim();
            if (txbTimKiem.Text == "")
            {
                FormUpdateKH_Load(sender, e);
            }
            else
            {
                string query = "Select * from CapNhatKhachHang where " +
                                   "MaKH like '%" + name + "%' OR " +
                                   "TenKH like '%" + name + "%' OR " +
                                   "DiaChiKH like '%" + name + "%' OR " +
                                   "SdtKH like '%" + name + "%' OR " +
                                   "SoLanMua like '%" + name + "%'";
                dataGridViewKH.DataSource = modify.Table(query);
            }
        }
    }
}
