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
namespace DoAnNhom5.FormsQLyBanHang
{
    public partial class FormGiaoHang : Form
    {
        SqlConnection conn;
        public FormGiaoHang()
        {
            InitializeComponent();
        }

        private void FormGiaoHang_Load(object sender, EventArgs e)
        {
            string ckn = @"Data Source=BUIHOANG\SQLEXPRESS;Initial Catalog=QLCHBN1;Integrated Security=True;TrustServerCertificate=True"; conn = new SqlConnection();
            conn = new SqlConnection();
            conn.ConnectionString = ckn;
            conn.Open();
            string sql = "Select * from Hoadon";
            loadgrid(sql);
            /////////////////////////////////////
            string sql1 = "select * from Hoadon where Tinhtrang=N'Chưa giao'";
            SqlDataAdapter da = new SqlDataAdapter(sql1, conn);
            DataSet ds1 = new DataSet();
            da.Fill(ds1);
            DataTable dt1 = ds1.Tables[0];
            cmbLH.DataSource = dt1;
            cmbLH.DisplayMember = "MaHD";
            cmbLH.ValueMember = "MaHD";
        }
        public void loadgrid(string sql)
        {
            SqlDataAdapter sqldt = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            DataSet ds = new DataSet();
            sqldt.Fill(dt);
            sqldt.Fill(ds);

            dataGridViewLDH.DataSource = dt;
            dataGridViewLDH.Columns[0].HeaderText = "Mã hóa đơn";
            dataGridViewLDH.Columns[1].HeaderText = "Mã mặt hàng";
            dataGridViewLDH.Columns[2].HeaderText = "Số lượng";

            dataGridViewLDH.Columns[3].HeaderText = "Tổng tiền";
            dataGridViewLDH.Columns[4].HeaderText = "Mã khách hàng";

            dataGridViewLDH.Columns[0].Width = 200;
            dataGridViewLDH.Columns[1].Width = 200;
            dataGridViewLDH.Columns[2].Width = 200;
            dataGridViewLDH.Columns[3].Width = 200;


            dataGridViewLDH.AllowUserToAddRows = false; //Không cho người dùng thêm dữ liệu trực tiếp
            dataGridViewLDH.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void cmbLH_SelectedIndexChanged(object sender, EventArgs e)
        {
            string sql = "Select TenKH,Diachi,SDT from Khachhang where MaKH in (Select MaKH from Hoadon where MaHD=N'" + cmbLH.SelectedValue + "' and Tinhtrang=N'Chưa giao')";


            SqlCommand sqlCommand = new SqlCommand(sql, conn);
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
            if (sqlDataReader.Read())
            {
                txttkh.Text = sqlDataReader.GetString(0);
                txbDiaChi.Text = sqlDataReader.GetString(1);
                txbSDT.Text = sqlDataReader.GetString(2);
            }
            sqlDataReader.Close();
            conn.Open();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string sql1 = "Insert into PhieuGiaoHang values(N'" + txtmpgh.Text + "','" + cmbLH.SelectedValue + "','" + txttkh.Text + "','" + txbDiaChi.Text + "','" + txbSDT.Text + "')";
            string sql2 = "UPdate Hoadon set Tinhtrang=N'Đã giao' where MaHD='" + cmbLH.SelectedValue + "'";
            SqlCommand sqlCommand2 = new SqlCommand(sql2, conn);
            sqlCommand2.ExecuteNonQuery();
            SqlCommand sqlCommand1 = new SqlCommand(sql1, conn);
            sqlCommand1.ExecuteNonQuery();
            //////////////
            MessageBox.Show("Thêm thành công!!", "Thông Báo", buttons: MessageBoxButtons.OK, MessageBoxIcon.Information);

            ///



        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // Khởi động chương trình Excel
            COMExcel.Application exApp = new COMExcel.Application();
            COMExcel.Workbook exBook; //Trong 1 chương trình Excel có nhiều Workbook
            COMExcel.Worksheet exSheet; //Trong 1 Workbook có nhiều Worksheet
            COMExcel.Range exRange;
            string sql;
            int hang = 0, cot = 0;
            DataTable tblThongtinphieunhap;
            exBook = exApp.Workbooks.Add(COMExcel.XlWBATemplate.xlWBATWorksheet);
            exSheet = (COMExcel.Worksheet)exBook.Worksheets[1];

            // Định dạng chung
            exRange = (COMExcel.Range)exSheet.Cells[1, 1];
            exRange.Range["A1:Z300"].Font.Name = "Times new roman"; //Font chữ
            exRange.Range["A1:z300"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["G1:V300"].MergeCells = true;
            exRange.Range["A1:B3"].Font.Size = 10;
            exRange.Range["A1:B3"].Font.Bold = true;
            exRange.Range["A1:B3"].Font.ColorIndex = 5; //Màu xanh da trời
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
            exRange.Range["C2:E2"].Font.ColorIndex = 3; //Màu đỏ
            exRange.Range["C2:E2"].MergeCells = true;
            exRange.Range["C2:E2"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["C2:E2"].Value = "PHIẾU GIAO HÀNG";
            // Biểu diễn thông tin chung của hóa đơn bán
            sql = "select CapNhatMatHang.MaMH,CapNhatMatHang.TenMH,CapNhatMatHang.Gia,Hoadon.Soluong,Hoadon.Tongtien,PhieuGiaoHang.TenKH,PhieuGiaoHang.Diachi,PhieuGiaoHang.SDT from Hoadon,CapNhatMatHang,PhieuGiaoHang where Hoadon.MaMH=CapNhatMatHang.MaMH and PhieuGiaoHang.MaHD=Hoadon.MaHD and PhieuGiaoHang.MaPGH='" + txtmpgh.Text + "' and PhieuGiaoHang.MaHD='" + cmbLH.Text + "'";
            SqlDataAdapter sqlCommand = new SqlDataAdapter(sql, conn);

            DataTable tblhd = new DataTable();
            sqlCommand.Fill(tblhd);
            exRange.Range["B4:C4"].MergeCells = true;
            exRange.Range["B4:C4"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["B4:C4"].Font.Bold = true;
            exRange.Range["B4:C4"].Value = "Mã phiếu giao hàng: " + txtmpgh.Text;
            exRange.Range["B5:C5"].MergeCells = true;
            exRange.Range["B5:C5"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["B5:C5"].Font.Bold = true;
            exRange.Range["B5:C5"].Value = "Mã hóa đơn: " + cmbLH.Text;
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
            //Tạo dòng tiêu đề bảng
            exRange.Range["A9:F9"].Font.Bold = true;
            exRange.Range["A9:F9"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["C9:F9"].ColumnWidth = 12;
            exRange.Range["B9:B9"].Value = "Mã mặt hàng";
            exRange.Range["C9:C9"].Value = "Tên mặt hàng";
            exRange.Range["D9:D9"].Value = "Đơn Giá";
            exRange.Range["E9:E9"].Value = "Số lượng";
            exRange.Range["F9:F9"].Value = "Thành tiền";

            for (hang = 0; hang < tblhd.Rows.Count; hang++)
            {
                //Điền số thứ tự vào cột 1 từ dòng 12

                for (cot = 0; cot < tblhd.Columns.Count; cot++)
                //Điền thông tin hàng từ cột thứ 2, dòng 12
                {
                    exSheet.Cells[cot + 2, hang + 10] = tblhd.Rows[hang][cot].ToString();

                }
            }
            string sql1 = "select Sum(Hoadon.Tongtien) from Hoadon,CapNhatMatHang,PhieuGiaoHang where Hoadon.MaMH=CapNhatMatHang.MaMH and PhieuGiaoHang.MaHD=Hoadon.MaHD and PhieuGiaoHang.MaPGH='" + txtmpgh.Text + "' and PhieuGiaoHang.MaHD='" + cmbLH.Text + "'";
            int S = 0;
            SqlCommand sqlCommand1 = new SqlCommand(sql1, conn);
            SqlDataReader sqlDataReader = sqlCommand1.ExecuteReader(CommandBehavior.CloseConnection);
            if (sqlDataReader.Read())
            {
                S = Convert.ToInt32(sqlDataReader.GetValue(0).ToString());
            }
            sqlDataReader.Close();
            conn.Open();
            string b = "B" + (10 + hang) + ":" + "F" + (10 + hang);

            exRange.Range[b].MergeCells = true;
            exRange.Range[b].Font.Bold = true;
            exRange.Range[b].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignRight;
            exRange.Range[b].Value = "Tổng tiền: " + S;
            exApp.Visible = true;
            string sql3 = "select * from Hoadon where Tinhtrang=N'Chưa giao'";
            SqlDataAdapter da = new SqlDataAdapter(sql3, conn);
            DataSet ds1 = new DataSet();
            da.Fill(ds1);
            DataTable dt1 = ds1.Tables[0];
            if (dt1.Rows.Count != 0)
            {
                cmbLH.DataSource = dt1;
                cmbLH.DisplayMember = "MaHD";
                cmbLH.ValueMember = "MaHD";
            }
            else
            {
                cmbLH.Text = "";
            }
            FormGiaoHang_Load(sender, e);
        }

        private void dataGridViewLDH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtmpgh.Text = dataGridViewLDH.CurrentRow.Cells[0].Value.ToString();
            cmbLH.Text = dataGridViewLDH.CurrentRow.Cells[1].Value.ToString();
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
