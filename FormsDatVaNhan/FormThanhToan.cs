using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using COMExcel = Microsoft.Office.Interop.Excel;

namespace DoAnNhom5.FormsĐặt_và_nhận
{
    public partial class FormThanhToan : Form
    {
        SqlConnection conn;

        public FormThanhToan()
        {
            InitializeComponent();
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormThanhToan_Load(object sender, EventArgs e)
        {
            string ckn = @"Data Source=BUIHOANG\SQLEXPRESS;Initial Catalog=QLCHBN1;Integrated Security=True;TrustServerCertificate=True";
            conn = new SqlConnection(ckn);
            conn.Open();

            // Load danh sách các đơn hàng chưa thanh toán vào ComboBox
            string sql2 = "SELECT * FROM LapDonHang1 WHERE Tinhtrang = N'Chưa thanh toán'";
            SqlDataAdapter da1 = new SqlDataAdapter(sql2, conn);
            DataSet ds2 = new DataSet();
            da1.Fill(ds2);
            DataTable dt2 = ds2.Tables[0];

            if (dt2.Rows.Count > 0)
            {
                cbomdh.DataSource = dt2;
                cbomdh.DisplayMember = "MaDH";
                cbomdh.ValueMember = "MaDH";
            }
            else
            {
                cbomdh.DataSource = null;
                cbomdh.Items.Clear();
                MessageBox.Show("Không có đơn hàng nào chưa thanh toán!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            string sql = "SELECT * FROM ThanhToan";
            loadgrid(sql);
        }

        public void loadgrid(string sql)
        {
            SqlDataAdapter sqldt = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            sqldt.Fill(dt);

            dataGridViewTT.DataSource = dt;

            // Đặt lại tiêu đề cho các cột
            dataGridViewTT.Columns[0].HeaderText = "Mã phiếu thanh toán";
            dataGridViewTT.Columns[1].HeaderText = "Mã đơn hàng";
            dataGridViewTT.Columns[2].HeaderText = "Mã nhà cung cấp";
            dataGridViewTT.Columns[3].HeaderText = "Số tài khoản";

            // Đặt độ rộng cho các cột
            dataGridViewTT.Columns[0].Width = 200;
            dataGridViewTT.Columns[1].Width = 200;
            dataGridViewTT.Columns[2].Width = 200;
            dataGridViewTT.Columns[3].Width = 200;

            // Không cho phép người dùng thêm dữ liệu trực tiếp vào DataGridView
            dataGridViewTT.AllowUserToAddRows = false;
            dataGridViewTT.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txbptt.Text) || cbomdh.SelectedIndex == -1 || string.IsNullOrEmpty(txtmncc.Text) || string.IsNullOrEmpty(txbSTK.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Thêm thông tin thanh toán vào bảng ThanhToan
            string sql1 = $"INSERT INTO ThanhToan VALUES (N'{txbptt.Text}', '{cbomdh.SelectedValue}', '{txtmncc.Text}', '{txbSTK.Text}')";
            SqlCommand sqlCommand1 = new SqlCommand(sql1, conn);
            sqlCommand1.ExecuteNonQuery();

            // Cập nhật trạng thái của đơn hàng đã thanh toán
            string sql2 = $"UPDATE LapDonHang1 SET Tinhtrang = N'Đã thanh toán' WHERE MaDH = '{cbomdh.SelectedValue}'";
            SqlCommand sqlCommand2 = new SqlCommand(sql2, conn);
            sqlCommand2.ExecuteNonQuery();

            MessageBox.Show("Thêm thành công!!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Refresh lại DataGridView
            string sql = "SELECT * FROM ThanhToan";
            loadgrid(sql);
        }

        private void cbomdh_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Lấy thông tin nhà cung cấp từ bảng CapNhatNhaCungCap
            string sql1 = $"SELECT MaNCC, TenNCC, StkNCC FROM CapNhatNhaCungCap WHERE MaNCC IN (SELECT MaNCC FROM LapDonHang1 WHERE MaDH = '{cbomdh.SelectedValue}')";
            SqlCommand sqlCommand = new SqlCommand(sql1, conn);
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

            if (sqlDataReader.Read())
            {
                txtmncc.Text = sqlDataReader.GetString(0);
                txbTen.Text = sqlDataReader.GetString(1);
                txbSTK.Text = sqlDataReader.GetString(2);
            }

            sqlDataReader.Close();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txbptt.Text) || cbomdh.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn phiếu thanh toán để sửa!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Khởi động chương trình Excel
            COMExcel.Application exApp = new COMExcel.Application();
            COMExcel.Workbook exBook = exApp.Workbooks.Add(COMExcel.XlWBATemplate.xlWBATWorksheet);
            COMExcel.Worksheet exSheet = (COMExcel.Worksheet)exBook.Worksheets[1];
            COMExcel.Range exRange;

            // Định dạng chung
            exRange = (COMExcel.Range) exSheet.Cells[1, 1];
            exRange.Range["A1:Z300"].Font.Name = "Times New Roman"; // Font chữ
            exRange.Range["A1:Z300"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["G1:V300"].MergeCells = true;
            exRange.Range["A1:B3"].Font.Size = 10;
            exRange.Range["A1:B3"].Font.Bold = true;
            exRange.Range["A1:B3"].Font.ColorIndex = 5; // Màu xanh da trời
            exRange.Range["A1:A1"].ColumnWidth = 7;
            exRange.Range["B1:B1"].ColumnWidth = 15;
            exRange.Range["C11:C11"].ColumnWidth = 15;
            exRange.Range["A1:B1"].MergeCells = true;
            exRange.Range["A1:B1"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["A1:B1"].Value = "Shop B.A.";
            exRange.Range["A2:B2"].MergeCells = true;
            exRange.Range["A2:B2"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["A2:B2"].Value = "Chùa Bộc - Hà Nội";
            exRange.Range["A3:B3"].MergeCells = true;
            exRange.Range["A3:B3"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["A3:B3"].Value = "Điện thoại: (04)38526419";
            exRange.Range["C2:E2"].Font.Size = 16;
            exRange.Range["C2:E2"].Font.Bold = true;
            exRange.Range["C2:E2"].Font.ColorIndex = 3; // Màu đỏ
            exRange.Range["C2:E2"].MergeCells = true;
            exRange.Range["C2:E2"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["C2:E2"].Value = "PHIẾU THANH TOÁN";

            // Biểu diễn thông tin chi tiết của hóa đơn thanh toán
            string sql = $"SELECT CapNhatMatHang.MaMH, CapNhatMatHang.TenMH, LapDonHang1.SoLuong, LapDonHang1.DonGia, LapDonHang1.TongTien FROM CapNhatMatHang, LapDonHang1, ThanhToan WHERE LapDonHang1.MaMH = CapNhatMatHang.MaMH AND ThanhToan.MaDH = LapDonHang1.MaDH AND ThanhToan.MaDH = '{cbomdh.SelectedValue}' AND ThanhToan.MaHDTT = '{txbptt.Text}'";
            SqlDataAdapter sqlCommand = new SqlDataAdapter(sql, conn);
            DataTable tblhd = new DataTable();
            sqlCommand.Fill(tblhd);

            // Đặt các thông tin mã phiếu thanh toán và mã đơn hàng
            exRange.Range["B4:C4"].MergeCells = true;
            exRange.Range["B4:C4"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["B4:C4"].Font.Bold = true;
            exRange.Range["B4:C4"].Value = "Mã thanh toán: " + txbptt.Text;
            exRange.Range["B5:C5"].MergeCells = true;
            exRange.Range["B5:C5"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["B5:C5"].Font.Bold = true;
            exRange.Range["B5:C5"].Value = "Mã hóa đơn: " + cbomdh.Text;

            // Tạo tiêu đề bảng
            exRange.Range["A6:F6"].Font.Bold = true;
            exRange.Range["A6:F6"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["C6:F6"].ColumnWidth = 12;
            exRange.Range["B6:B6"].Value = "Mã mặt hàng";
            exRange.Range["C6:C6"].Value = "Tên mặt hàng";
            exRange.Range["D6:D6"].Value = "Số lượng";
            exRange.Range["E6:E6"].Value = "Đơn giá";
            exRange.Range["F6:F6"].Value = "Thành tiền";

            // Điền thông tin hàng từ DataTable vào Excel
            int hang = 0;
            int cot = 0;
            for (hang = 0; hang < tblhd.Rows.Count; hang++)
            {
                for (cot = 0; cot < tblhd.Columns.Count; cot++)
                {
                    exSheet.Cells[cot + 2, hang + 7] = tblhd.Rows[hang][cot].ToString();
                }
            }

            // Tính tổng tiền của hóa đơn
            string sql1 = $"SELECT SUM(LapDonHang1.TongTien) FROM CapNhatMatHang, LapDonHang1 WHERE LapDonHang1.MaMH = CapNhatMatHang.MaMH AND LapDonHang1.MaDH = '{cbomdh.SelectedValue}'";
            int S = 0;
            SqlCommand sqlCommand1 = new SqlCommand(sql1, conn);
            SqlDataReader sqlDataReader = sqlCommand1.ExecuteReader();

            if (sqlDataReader.Read())
            {
                S = Convert.ToInt32(sqlDataReader.GetValue(0).ToString());
            }

            sqlDataReader.Close();

            // Định dạng ô hiển thị tổng tiền
            string b = $"B{7 + hang}:F{7 + hang}";
            exRange.Range[b].MergeCells = true;
            exRange.Range[b].Font.Bold = true;
            exRange.Range[b].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignRight;
            exRange.Range[b].Value = "Tổng tiền: " + S;

            // Hiển thị Excel
            exApp.Visible = true;

            // Cập nhật lại ComboBox danh sách đơn hàng chưa thanh toán
            string sql3 = "SELECT * FROM LapDonHang1 WHERE Tinhtrang = N'Chưa thanh toán'";
            SqlDataAdapter da1 = new SqlDataAdapter(sql3, conn);
            DataSet ds2 = new DataSet();
            da1.Fill(ds2);
            DataTable dt2 = ds2.Tables[0];

            if (dt2.Rows.Count > 0)
            {
                cbomdh.DataSource = dt2;
                cbomdh.DisplayMember = "MaDH";
                cbomdh.ValueMember = "MaDH";
            }
            else
            {
                cbomdh.DataSource = null;
                cbomdh.Items.Clear();
            }

            // Refresh lại DataGridView
            string sql4 = "SELECT * FROM ThanhToan";
            loadgrid(sql4);
        }

        private void dataGridViewTT_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dataGridViewTT.Rows[e.RowIndex];

                // Lấy thông tin từ DataGridView để hiển thị lên TextBox và ComboBox
                txbptt.Text = row.Cells[0].Value.ToString();
                cbomdh.Text = row.Cells[1].Value.ToString();
            }
        }
    }
}
