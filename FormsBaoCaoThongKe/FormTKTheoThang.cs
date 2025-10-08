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
using COMExcel = Microsoft.Office.Interop.Excel;
namespace DoAnNhom5.FormsBaoCaoThongKe
{
    public partial class FormTKTheoThang : Form
    {
        SqlConnection conn;
        public FormTKTheoThang()
        {
            InitializeComponent();
        }

        private void FormTKTheoThang_Load(object sender, EventArgs e)
        {

            string ckn = @"Data Source=BUIHOANG\SQLEXPRESS;Initial Catalog=QLCHBN1;Integrated Security=True;TrustServerCertificate=True"; conn = new SqlConnection();
            conn.ConnectionString = ckn;
            conn.Open();
            string sql = "Select * from Hoadon";
            loadgrid(sql);
        }
        public void loadgrid(string sql)
        {
            SqlDataAdapter sqldt = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            DataSet ds = new DataSet();
            sqldt.Fill(dt);
            sqldt.Fill(ds);

            dataGridViewMH.DataSource = dt;
            dataGridViewMH.Columns[0].HeaderText = "Mã hóa đơn";
            dataGridViewMH.Columns[1].HeaderText = "Mã mặt hàng";
            dataGridViewMH.Columns[2].HeaderText = "Số lượng";

            dataGridViewMH.Columns[3].HeaderText = "Tổng tiền";
            dataGridViewMH.Columns[4].HeaderText = "Mã khách hàng";

            dataGridViewMH.Columns[0].Width = 200;
            dataGridViewMH.Columns[1].Width = 200;
            dataGridViewMH.Columns[2].Width = 200;
            dataGridViewMH.Columns[3].Width = 200;


            dataGridViewMH.AllowUserToAddRows = false; //Không cho người dùng thêm dữ liệu trực tiếp
            dataGridViewMH.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sql = "select * from Hoadon where Ngaylap between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
            loadgrid(sql);

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            COMExcel.Application exApp = new COMExcel.Application();
            COMExcel.Workbook exBook;
            COMExcel.Worksheet exSheet;
            COMExcel.Range exRange;
            string sql;
            int hang = 0, cot = 0;
            DataTable tblThongtinphieunhap;
            exBook = exApp.Workbooks.Add(COMExcel.XlWBATemplate.xlWBATWorksheet);
            exSheet = (COMExcel.Worksheet)exBook.Worksheets[1];

            // Định dạng chung cho Excel
            exRange = (COMExcel.Range) exSheet.Cells[1, 1];
            exRange.Range["A1:Z300"].Font.Name = "Times New Roman";
            exRange.Range["A1:Z300"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            // Các định dạng khác...

            // Xuất thông tin hóa đơn vào Excel
            sql = "select MaHD,MaMH,Soluong,Tongtien from Hoadon where Ngaylap between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
            SqlDataAdapter sqlCommand = new SqlDataAdapter(sql, conn);
            DataTable tblhd = new DataTable();
            sqlCommand.Fill(tblhd);

            // Ghi dữ liệu vào Excel
            for (hang = 0; hang < tblhd.Rows.Count; hang++)
            {
                for (cot = 0; cot < tblhd.Columns.Count; cot++)
                {
                    exSheet.Cells[hang + 7, cot + 2] = tblhd.Rows[hang][cot].ToString();
                }
            }

            // Tính tổng tiền
            sql = "select Sum(Hoadon.Tongtien) from Hoadon where Ngaylap between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
            SqlCommand sqlCommand1 = new SqlCommand(sql, conn);
            conn.Open(); // Mở kết nối trước khi thực hiện query
            int S = Convert.ToInt32(sqlCommand1.ExecuteScalar());
            conn.Close(); // Đóng kết nối sau khi hoàn thành

            // Định dạng ô hiển thị tổng tiền
            string b = "B" + (7 + hang) + ":F" + (7 + hang);
            exRange.Range[b].MergeCells = true;
            exRange.Range[b].Font.Bold = true;
            exRange.Range[b].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignRight;
            exRange.Range[b].Value = "Tổng tiền: " + S;

            exApp.Visible = true; // Hiển thị Excel
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
