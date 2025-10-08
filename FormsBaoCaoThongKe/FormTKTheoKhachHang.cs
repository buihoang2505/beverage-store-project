using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using COMExcel = Microsoft.Office.Interop.Excel;

namespace DoAnNhom5.FormsBaoCaoThongKe
{
    public partial class FormTKTheoKhachHang : Form
    {
        SqlConnection conn;

        public FormTKTheoKhachHang()
        {
            InitializeComponent();
        }

        private void FormTKTheoKhachHang_Load(object sender, EventArgs e)
        {
            string ckn = @"Data Source=BUIHOANG\SQLEXPRESS;Initial Catalog=QLCHBN1;Integrated Security=True;TrustServerCertificate=True";
            conn = new SqlConnection(ckn);
            conn.Open();
            string sql = "SELECT TenKH, Diachi, SDT FROM Khachhang GROUP BY TenKH, Diachi, SDT";
            loadgrid(sql);
        }

        public void loadgrid(string sql)
        {
            SqlDataAdapter sqldt = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            sqldt.Fill(dt);

            dataGridViewLDH.DataSource = dt;

            dataGridViewLDH.Columns[0].HeaderText = "Tên khách hàng";
            dataGridViewLDH.Columns[1].HeaderText = "Địa chỉ";
            dataGridViewLDH.Columns[2].HeaderText = "Số điện thoại";

            dataGridViewLDH.Columns[0].Width = 300;
            dataGridViewLDH.Columns[1].Width = 300;
            dataGridViewLDH.Columns[2].Width = 300;

            dataGridViewLDH.AllowUserToAddRows = false; // Không cho người dùng thêm dữ liệu trực tiếp
            dataGridViewLDH.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void button1_Click(object sender, EventArgs e)
        {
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
            exRange.Range["C2:E2"].Value = "DANH SÁCH KHÁCH HÀNG";

            // Lấy dữ liệu từ cơ sở dữ liệu
            string sql = "SELECT * FROM Khachhang";
            SqlDataAdapter sqlCommand = new SqlDataAdapter(sql, conn);
            DataTable tblhd = new DataTable();
            sqlCommand.Fill(tblhd);

            // Tạo dòng tiêu đề bảng
            exRange.Range["A9:F9"].Font.Bold = true;
            exRange.Range["A9:F9"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["C9:F9"].ColumnWidth = 12;
            exRange.Range["B9:B9"].Value = "Mã Khách Hàng";
            exRange.Range["C9:C9"].Value = "Tên Khách Hàng";
            exRange.Range["D9:D9"].Value = "Địa Chỉ";
            exRange.Range["E9:E9"].Value = "Số Điện thoại";

            // Điền dữ liệu vào bảng
            for (int hang = 0; hang < tblhd.Rows.Count; hang++)
            {
                for (int cot = 0; cot < tblhd.Columns.Count; cot++)
                {
                    exSheet.Cells[hang + 10, cot + 2] = tblhd.Rows[hang][cot].ToString();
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
