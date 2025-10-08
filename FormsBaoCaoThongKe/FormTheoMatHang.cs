using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using COMExcel = Microsoft.Office.Interop.Excel;

namespace DoAnNhom5.FormsBaoCaoThongKe
{
    public partial class FormTheoMatHang : Form
    {
        SqlConnection conn;
        public FormTheoMatHang()
        {
            InitializeComponent();
        }

        private void FormTheoMatHang_Load(object sender, EventArgs e)
        {
            string ckn = @"Data Source=BUIHOANG\SQLEXPRESS;Initial Catalog=QLCHBN1;Integrated Security=True;TrustServerCertificate=True";
            conn = new SqlConnection();
            conn.ConnectionString = ckn;
            conn.Open();
            string sql = "Select * from CapNhatMatHang";
            loadgrid(sql);
        }

        public void loadgrid(string sql)
        {
            SqlDataAdapter sqldt = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            sqldt.Fill(dt);

            dataGridViewMH.DataSource = dt;
            dataGridViewMH.Columns[0].HeaderText = "Mã mặt hàng";
            dataGridViewMH.Columns[1].HeaderText = "Tên mặt hàng";
            dataGridViewMH.Columns[2].HeaderText = "Mã loại hàng";
            dataGridViewMH.Columns[3].HeaderText = "Giá";
            dataGridViewMH.Columns[4].HeaderText = "Số lượng";

            dataGridViewMH.Columns[0].Width = 200;
            dataGridViewMH.Columns[1].Width = 200;
            dataGridViewMH.Columns[2].Width = 200;
            dataGridViewMH.Columns[3].Width = 200;
            dataGridViewMH.Columns[4].Width = 200;

            dataGridViewMH.AllowUserToAddRows = false; // Không cho người dùng thêm dữ liệu trực tiếp
            dataGridViewMH.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Khởi động chương trình Excel
            COMExcel.Application exApp = new COMExcel.Application();
            COMExcel.Workbook exBook = exApp.Workbooks.Add(COMExcel.XlWBATemplate.xlWBATWorksheet);
            COMExcel.Worksheet exSheet = (COMExcel.Worksheet)exBook.Worksheets[1];
            COMExcel.Range exRange;

            // Định dạng chung
            exRange = (COMExcel.Range)exSheet.Cells[1, 1];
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
            exRange.Range["C2:E2"].Value = "DANH SÁCH MẶT HÀNG";

            // Lấy dữ liệu từ cơ sở dữ liệu
            string sql = "SELECT * FROM CapNhatMatHang";
            SqlDataAdapter sqlCommand = new SqlDataAdapter(sql, conn);
            DataTable tblhd = new DataTable();
            sqlCommand.Fill(tblhd);

            // Tạo dòng tiêu đề bảng
            exRange.Range["A6:F6"].Font.Bold = true;
            exRange.Range["A6:F6"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["C6:F6"].ColumnWidth = 12;
            exRange.Range["A6:A6"].Value = "Mã mặt hàng";
            exRange.Range["B6:B6"].Value = "Tên mặt hàng";
            exRange.Range["C6:C6"].Value = "Mã loại hàng";
            exRange.Range["D6:D6"].Value = "Đơn giá";
            exRange.Range["E6:E6"].Value = "Số lượng";

            // Điền dữ liệu vào bảng
            for (int hang = 0; hang < tblhd.Rows.Count; hang++)
            {
                for (int cot = 0; cot < tblhd.Columns.Count; cot++)
                {
                    exSheet.Cells[hang + 7, cot + 1] = tblhd.Rows[hang][cot].ToString();
                }
            }

            exApp.Visible = true;
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
