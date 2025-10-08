using DoAnNhom5.Class;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace DoAnNhom5.FormsDanhMuc
{
    public partial class FormUpdateGoodsType : Form
    {

        string connectionString = @"Data Source =LAPTOP-SHDFOID4; Initial Catalog=QLCHBN1; Integrated Security = True; Trust Server Certificate = True";
        public FormUpdateGoodsType()
        {
            InitializeComponent();
            this.Load += FormUpdateGoodsType_Load;
        }
        private void btnX_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        ModifyTSX modify = new ModifyTSX();
        QuanLyMH quanLyMH;
        private void LoadDataToComboBox()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Mở kết nối
                    connection.Open();

                    // Câu truy vấn SQL để lấy dữ liệu từ cột MaLH


                    string query = "SELECT MaLH,TenLH FROM CapNhatLoaiHang";


                    SqlDataAdapter da = new SqlDataAdapter(query, connection);
                    DataSet ds1 = new DataSet();
                    da.Fill(ds1);
                    DataTable dt1 = ds1.Tables[0];
                    cmbLH.DataSource = dt1;
                    cmbLH.DisplayMember = "TenLH";
                    cmbLH.ValueMember = "MaLH";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void cmbLH_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDataToDataGridView();
            DeleteTextBoxes();
        }
        private void FormUpdateGoodsType_Load(object sender, EventArgs e)
        {
            LoadDataToComboBox();
            DeleteTextBoxes();
        }
        private void LoadDataToDataGridView()
        {
            try
            {
                if (cmbLH.SelectedItem != null)
                {
                    string selectedMaLH = cmbLH.SelectedItem.ToString();

                    string query = "select * from CapNhatMatHang";

                    dataGridViewMH.DataSource = modify.Table(query);
                    dataGridViewMH.Columns[0].HeaderText = "Mã mặt hàng";
                    dataGridViewMH.Columns[1].HeaderText = "Tên mặt hàng";
                    dataGridViewMH.Columns[2].HeaderText = "Mã loại hàng";
                    dataGridViewMH.Columns[3].HeaderText = "Giá";
                    dataGridViewMH.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private bool CheckTextBoxes()
        {
            if (txbMa.Text == "")
            {
                MessageBox.Show("Mời bạn nhập mã MH");
                return false;
            }
            if (txbTen.Text == "")
            {
                MessageBox.Show("Mời bạn nhập tên MH");
                return false;
            }
            if (txbGia.Text == "")
            {
                MessageBox.Show("Mời bạn nhập giá MH");
                return false;
            }
            return true;
        }
        private void DeleteTextBoxes()
        {
            txbMa.Text = "";
            txbTen.Text = "";
            txbMa.Text = "";
        }
        private void GetValuesTextBoxes()
        {
            string maMH = txbMa.Text;
            string tenMH = txbTen.Text;
            quanLyMH = new QuanLyMH(maMH, tenMH);
        }
        private void dataGridViewMH_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            txbMa.Text = dataGridViewMH.CurrentRow.Cells[0].Value.ToString();//maNCC
            txbTen.Text = dataGridViewMH.CurrentRow.Cells[1].Value.ToString();//tenNCC
            cmbLH.Text = dataGridViewMH.CurrentRow.Cells[2].Value.ToString();//tenNCC
            txbGia.Text = dataGridViewMH.CurrentRow.Cells[3].Value.ToString();//tenNCC

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (CheckTextBoxes())
            {
                GetValuesTextBoxes();
                string query = "UPDATE CapNhatMatHang SET TenMH = '" + quanLyMH.TenMH + "',MaLH=N'" + cmbLH.SelectedValue + "',Gia='" + Convert.ToInt32(txbGia.Text) + "' WHERE MaMH = '" + quanLyMH.MaMH + "'";
                try
                {
                    if (MessageBox.Show("Bạn có muốn sửa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        modify.Command(query);
                        MessageBox.Show("Sửa thành công!");
                        FormUpdateGoodsType_Load(sender, e);
                        LoadDataToDataGridView();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi sửa: " + ex.Message);
                }
            }
        }
        private void txbTimKiem_TextChanged(object sender, EventArgs e)
        {
            string name = txbTimKiem.Text.Trim();
            if (txbTimKiem.Text == "")
            {
                FormUpdateGoodsType_Load(sender, e);
                LoadDataToDataGridView();
            }
            else
            {
                string query = "Select * from CapNhatMatHang where " +
                                   "MaMH like '%" + name + "%' OR " +
                                   "TenMH like '%" + name + "%'";
                dataGridViewMH.DataSource = modify.Table(query);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (CheckTextBoxes())
            {
                GetValuesTextBoxes();
                string query = "INSERT INTO CapNhatMatHang(MaMH,TenMH,MaLH,Gia,Soluong) VALUES ('" + txbMa.Text + "', N'" + txbTen.Text + "',N'" + cmbLH.SelectedValue + "',N'" + Convert.ToInt32(txbGia.Text) + "','"+Convert.ToInt32(txtsl.Text)+"')";
                try
                {
                    if (MessageBox.Show("Bạn có muốn thêm vào không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        modify.Command(query);
                        MessageBox.Show("Thêm thành công!");
                        FormUpdateGoodsType_Load(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thêm: " + ex.Message);
                }
            }
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (CheckTextBoxes())
            {
                GetValuesTextBoxes();
                string query = "UPDATE CapNhatMatHang SET TenMH = N'" + quanLyMH.TenMH + "',MaLH=N'" + cmbLH.SelectedValue + "',Gia='" + Convert.ToInt32(txbGia.Text) + "',Soluong='"+Convert.ToInt32(txtsl.Text)+"' WHERE MaMH = '" + quanLyMH.MaMH + "'";
                try
                {
                    if (MessageBox.Show("Bạn có muốn sửa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        modify.Command(query);
                        MessageBox.Show("Sửa thành công!");
                        FormUpdateGoodsType_Load(sender, e);
                        LoadDataToDataGridView();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi sửa: " + ex.Message);
                }
            }
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (dataGridViewMH.SelectedRows.Count == 1)
            {
                string choose = dataGridViewMH.SelectedRows[0].Cells[0].Value.ToString();
                string query = "DELETE FROM CapNhatMatHang WHERE MaMH = '" + choose + "'";
                try
                {
                    if (MessageBox.Show("Bạn có muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        modify.Command(query);
                        MessageBox.Show("Xóa thành công!");
                        FormUpdateGoodsType_Load(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message);
                }
            }
        }
    }
}
