using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using COMExcel = Microsoft.Office.Interop.Excel;

namespace DoAnNhom5.FormsQLyBanHang
{
    public partial class FormLapPhieuGhiNo : Form
    {
        SqlConnection conn;

        public FormLapPhieuGhiNo()
        {
            InitializeComponent();
        }

        private void FormLapPhieuGhiNo_Load(object sender, EventArgs e)
        {
            // Khởi tạo kết nối đến cơ sở dữ liệu
            string connectionString = @"Data Source=BUIHOANG\SQLEXPRESS;Initial Catalog=QLCHBN1;Integrated Security=True;TrustServerCertificate=True";
            conn = new SqlConnection(connectionString);
            conn.Open();

            // Load dữ liệu vào DataGridView từ bảng PhieuGhiNo
            string sql = "SELECT * FROM PhieuGhiNo";
            loadgrid(sql);

            // Load danh sách mặt hàng từ bảng CapNhatMatHang vào ComboBox
            string sql1 = "SELECT * FROM CapNhatMatHang";
            SqlDataAdapter da = new SqlDataAdapter(sql1, conn);
            DataTable dt1 = new DataTable();
            da.Fill(dt1);
            cmbLH.DataSource = dt1;
            cmbLH.DisplayMember = "TenMH";
            cmbLH.ValueMember = "MaMH";
        }

        public void loadgrid(string sql)
        {
            SqlDataAdapter sqldt = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            sqldt.Fill(dt);

            dataGridViewLDH.DataSource = dt;

            // Đặt lại tiêu đề cho các cột
            dataGridViewLDH.Columns[0].HeaderText = "Mã phiếu ghi nợ";
            dataGridViewLDH.Columns[1].HeaderText = "Mã mặt hàng";
            dataGridViewLDH.Columns[2].HeaderText = "Ngày ghi nợ";
            dataGridViewLDH.Columns[3].HeaderText = "Số lượng";
            dataGridViewLDH.Columns[4].HeaderText = "Giá";
            dataGridViewLDH.Columns[5].HeaderText = "Tổng tiền";
            dataGridViewLDH.Columns[6].HeaderText = "Tên khách hàng";
            dataGridViewLDH.Columns[7].HeaderText = "Địa chỉ";
            dataGridViewLDH.Columns[8].HeaderText = "Số điện thoại";

            // Đặt độ rộng cho các cột
            dataGridViewLDH.Columns[0].Width = 200;
            dataGridViewLDH.Columns[1].Width = 200;
            dataGridViewLDH.Columns[2].Width = 200;
            dataGridViewLDH.Columns[3].Width = 200;
            dataGridViewLDH.Columns[4].Width = 200;
            dataGridViewLDH.Columns[5].Width = 200;
            dataGridViewLDH.Columns[6].Width = 200;
            dataGridViewLDH.Columns[7].Width = 200;
            dataGridViewLDH.Columns[8].Width = 200;

            // Không cho phép người dùng thêm dữ liệu trực tiếp vào DataGridView
            dataGridViewLDH.AllowUserToAddRows = false;
            dataGridViewLDH.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void cmbLH_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Lấy giá của mặt hàng từ ComboBox
            string sql = "SELECT Gia FROM CapNhatMatHang WHERE MaMH = '" + cmbLH.SelectedValue + "'";
            SqlCommand sqlCommand = new SqlCommand(sql, conn);
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

            if (sqlDataReader.Read())
            {
                txtdg.Text = sqlDataReader.GetInt32(0).ToString();
            }

            sqlDataReader.Close();
        }

        private void txtsl_TextChanged(object sender, EventArgs e)
        {
            // Tính tổng tiền dựa trên số lượng và đơn giá
            try
            {
                int a = Convert.ToInt32(txtdg.Text);
                int b = Convert.ToInt32(txtsl.Text);
                txttongtien.Text = (a * b).ToString();
            }
            catch
            {
                // Xử lý ngoại lệ nếu có
            }
        }

        private void txbSDT_TextChanged(object sender, EventArgs e)
        {
            // Đếm số lượng khách hàng có thông tin tương tự
            string sql = "SELECT COUNT(*) FROM Khachhang WHERE TenKH = N'" + txttkh.Text + "' AND Diachi = N'" + txbDiaChi.Text + "' AND SDT = '" + txbSDT.Text + "'";
            SqlCommand sqlCommand = new SqlCommand(sql, conn);
            int count = Convert.ToInt32(sqlCommand.ExecuteScalar().ToString());
            txtslm.Text = count.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Thêm phiếu ghi nợ vào cơ sở dữ liệu
            string sql1 = "INSERT INTO PhieuGhiNo VALUES (N'" + txtmph.Text + "', '" + cmbLH.SelectedValue + "', '" + dtpngaygiao.Value.ToString("yyyy-MM-dd") + "', " + Convert.ToInt32(txtsl.Text) + ", " + Convert.ToInt32(txtdg.Text) + ", " + Convert.ToInt32(txttongtien.Text) + ", N'" + txttkh.Text + "', N'" + txbDiaChi.Text + "', '" + txbSDT.Text + "')";
            SqlCommand sqlCommand1 = new SqlCommand(sql1, conn);
            sqlCommand1.ExecuteNonQuery();

            // Reload lại dữ liệu
            FormLapPhieuGhiNo_Load(sender, e);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // Xuất phiếu ghi nợ ra file Excel
            COMExcel.Application exApp = new COMExcel.Application();
            COMExcel.Workbook exBook;
            COMExcel.Worksheet exSheet;
            COMExcel.Range exRange;
            string sql;
            int hang = 0, cot = 0;
            DataTable tblThongtinphieunhap;
            exBook = exApp.Workbooks.Add(COMExcel.XlWBATemplate.xlWBATWorksheet);
            exSheet = (COMExcel.Worksheet)exBook.Worksheets[1];

            // Định dạng file Excel
            exRange = (COMExcel.Range)exSheet.Cells[1, 1];
            exRange.Range["A1:Z300"].Font.Name = "Times New Roman";
            exRange.Range["A1:Z300"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["G1:V300"].MergeCells = true;
            exRange.Range["A1:B3"].Font.Size = 10;
            exRange.Range["A1:B3"].Font.Bold = true;
            exRange.Range["A1:B3"].Font.ColorIndex = 5;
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
            exRange.Range["C2:E2"].Font.ColorIndex = 3;
            exRange.Range["C2:E2"].MergeCells = true;
            exRange.Range["C2:E2"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["C2:E2"].Value = "PHIẾU GHI NỢ";

            // Xuất thông tin chi tiết của phiếu ghi nợ
            sql = "SELECT CapNhatMatHang.MaMH, CapNhatMatHang.TenMH, CapNhatMatHang.Gia, PhieuGhiNo.Soluong, PhieuGhiNo.Tongtien FROM PhieuGhiNo INNER JOIN CapNhatMatHang ON PhieuGhiNo.MaMH = CapNhatMatHang.MaMH WHERE PhieuGhiNo.MaPGN = @MaPGN";

            // Using SqlCommand instead of SqlDataAdapter to execute the query
            SqlCommand sqlCommand = new SqlCommand(sql, conn);
            sqlCommand.Parameters.AddWithValue("@MaPGN", txtmph.Text);
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

            // Load data into DataTable
            DataTable tblhd = new DataTable();
            tblhd.Load(sqlDataReader);

            exRange.Range["B4:C4"].MergeCells = true;
            exRange.Range["B4:C4"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["B4:C4"].Font.Bold = true;
            exRange.Range["B4:C4"].Value = "Mã phiếu ghi nợ: " + txtmph.Text;

            exRange.Range["B6:C6"].MergeCells = true;
            exRange.Range["B6:C6"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["B6:C6"].Font.Bold = true;
            exRange.Range["B6:C6"].Value = "Tên khách hàng: " + txttkh.Text;

            exRange.Range["B7:C7"].MergeCells = true;
            exRange.Range["B7:C7"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["B7:C7"].Font.Bold = true;
            exRange.Range["B7:C7"].Value = "Địa chỉ: " + txbDiaChi.Text;

            exRange.Range["B8:C8"].MergeCells = true;
            exRange.Range["B8:C8"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["B8:C8"].Font.Bold = true;
            exRange.Range["B8:C8"].Value = "SDT: " + txbSDT.Text;

            // Tiêu đề bảng
            exRange.Range["A9:F9"].Font.Bold = true;
            exRange.Range["A9:F9"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["C9:F9"].ColumnWidth = 12;
            exRange.Range["B9:B9"].Value = "Mã mặt hàng";
            exRange.Range["C9:C9"].Value = "Tên mặt hàng";
            exRange.Range["D9:D9"].Value = "Đơn Giá";
            exRange.Range["E9:E9"].Value = "Số lượng";
            exRange.Range["F9:F9"].Value = "Thành tiền";

            // Điền thông tin hàng từ DataTable vào Excel
            for (hang = 0; hang < tblhd.Rows.Count; hang++)
            {
                for (cot = 0; cot < tblhd.Columns.Count; cot++)
                {
                    exSheet.Cells[hang + 10, cot + 2] = tblhd.Rows[hang][cot].ToString();
                }
            }

            // Đóng SqlDataReader
            sqlDataReader.Close();

            // Tính tổng tiền của phiếu ghi nợ
            sql = "SELECT SUM(PhieuGhiNo.Tongtien) FROM PhieuGhiNo INNER JOIN CapNhatMatHang ON PhieuGhiNo.MaMH = CapNhatMatHang.MaMH WHERE PhieuGhiNo.MaPGN = @MaPGN";
            sqlCommand = new SqlCommand(sql, conn);
            sqlCommand.Parameters.AddWithValue("@MaPGN", txtmph.Text);
            int S = Convert.ToInt32(sqlCommand.ExecuteScalar());

            // Định dạng ô hiển thị tổng tiền
            string b = "B" + (10 + hang) + ":" + "F" + (10 + hang);
            exRange.Range[b].MergeCells = true;
            exRange.Range[b].Font.Bold = true;
            exRange.Range[b].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignRight;
            exRange.Range[b].Value = "Tổng tiền: " + S;

            // Hiển thị Excel
            exApp.Visible = true;
        }

        private void dataGridViewLDH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Lấy mã phiếu ghi nợ từ DataGridView khi người dùng chọn
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dataGridViewLDH.Rows[e.RowIndex];
                txtmph.Text = row.Cells[0].Value.ToString();
            }
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            // Đóng form
            this.Close();
        }
    }
}
