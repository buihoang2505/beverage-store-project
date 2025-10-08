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
    public partial class FormUpdateGoods : Form
    {
        public FormUpdateGoods()
        {
            InitializeComponent();
        }
        private void btnX_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        ModifyTSX modify = new ModifyTSX();
        QuanLyLH quanlyLH;
        private void FormUpdateGoods_Load(object sender, EventArgs e)
        {
            try
            {
                dataGridViewLH.DataSource = modify.Table("Select * from CapNhatLoaiHang");
                dataGridViewLH.Columns[0].HeaderText = "Mã loại hàng";
                dataGridViewLH.Columns[1].HeaderText = "Tên loại hàng";
                dataGridViewLH.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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
                MessageBox.Show("Mời bạn nhập mã loại hàng");
                return false;
            }
            if (txbTen.Text == "")
            {
                MessageBox.Show("Mời bạn nhập tên loại hàng");
                return false;
            }
          
            return true;
        }
        private void DeleteTextBoxes()
        {
            txbMa.Text = "";
            txbTen.Text = "";
          
        }
        private void GetValuesTextBoxes()
        {
            string maloaihang = txbMa.Text;
            string tenloaihang= txbTen.Text;
           
            quanlyLH = new QuanLyLH(maloaihang, tenloaihang);
        }
        private void dataGridViewNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txbMa.Text = dataGridViewLH.SelectedRows[0].Cells[0].Value.ToString();//maNCC
            txbTen.Text = dataGridViewLH.SelectedRows[0].Cells[1].Value.ToString();//tenNCC
          
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (CheckTextBoxes())
            {
                GetValuesTextBoxes();
                string query = "INSERT INTO CapNhatLoaiHang(MaLH,TenLH) VALUES ('" + quanlyLH.MaLH + "', N'" + quanlyLH.TenLH + "')";
                try
                {
                    if (MessageBox.Show("Bạn có muốn thêm vào không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        modify.Command(query);
                        MessageBox.Show("Thêm thành công!");
                        FormUpdateGoods_Load(sender, e);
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
                string query = "UPDATE CapNhatLoaiHang SET TenLH = N'" + quanlyLH.TenLH + "' WHERE MaLH = '" + quanlyLH.MaLH + "'";
                try
                {
                    if (MessageBox.Show("Bạn có muốn sửa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        modify.Command(query);
                        MessageBox.Show("Sửa thành công!");
                        FormUpdateGoods_Load(sender, e);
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
            if (dataGridViewLH.SelectedRows.Count == 1)
            {
                string choose = dataGridViewLH.SelectedRows[0].Cells[0].Value.ToString();
                string query = "DELETE FROM CapNhatLoaiHang WHERE MaLH = '" + choose + "'";
                try
                {
                    if (MessageBox.Show("Bạn có muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        modify.Command(query);
                        MessageBox.Show("Xóa thành công!");
                        FormUpdateGoods_Load(sender, e);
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
                FormUpdateGoods_Load(sender, e);
            }
            else
            {
                string query = "Select * from CapNhatLoaiHang where " +
                                   "MaLH like '%" + name + "%' OR " +                                  
                                   "TenLH like '%" + name + "%' OR " +
                                   "Gia like '%" + name + "%'";
                dataGridViewLH.DataSource = modify.Table(query);
            }
        }
    }
}
