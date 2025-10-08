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
    public partial class FormLapHoaDon : Form
    {
        SqlConnection conn;
        float c;
        public FormLapHoaDon()
        {
            InitializeComponent();
        }

        private void FormLapHoaDon_Load(object sender, EventArgs e)
        {
            c = 0;
            string ckn = @"Data Source=BUIHOANG\SQLEXPRESS;Initial Catalog=QLCHBN1;Integrated Security=True;TrustServerCertificate=True";
            conn = new SqlConnection();
            conn.ConnectionString = ckn;
            conn.Open();
            string sql = "Select * from Hoadon";
            loadgrid(sql);
            /////////////////////////////////////
            string sql1 = "select * from CapNhatMatHang";
            SqlDataAdapter da = new SqlDataAdapter(sql1, conn);
            DataSet ds1 = new DataSet();
            da.Fill(ds1);
            DataTable dt1 = ds1.Tables[0];
            cmbLH.DataSource = dt1;
            cmbLH.DisplayMember = "TenMH";
            cmbLH.ValueMember = "MaMH";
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
            string sql = "Select Gia,Soluong from CapNhatMatHang where MaMH='" + cmbLH.SelectedValue + "'";


            SqlCommand sqlCommand = new SqlCommand(sql, conn);
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
            if (sqlDataReader.Read())
            {
                txbDonGia.Text = sqlDataReader.GetInt32(0).ToString();
                txbslkho.Text = sqlDataReader.GetInt32(1).ToString();
            }
            sqlDataReader.Close();
            conn.Open();
        }

        private void txbSL_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txbGiamGia.Text == "")
                {
                    int a = Convert.ToInt32(txbDonGia.Text);
                    int b = Convert.ToInt32(txbSL.Text);
                    c = 0;
                    float tt = a * b * (1 - c);
                    txbTongTien.Text = "" + tt;
                }
                else
                {
                    int a = Convert.ToInt32(txbDonGia.Text);
                    int b = Convert.ToInt32(txbSL.Text);
                    c = float.Parse(txbGiamGia.Text) / 100;
                    float tt = a * b * (1 - c);
                    txbTongTien.Text = "" + tt;
                }

            }
            catch
            {

            }
        }

        private void txbGiamGia_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txbGiamGia.Text == "")
                {
                    int a = Convert.ToInt32(txbDonGia.Text);
                    int b = Convert.ToInt32(txbSL.Text);
                    c = 0;
                    float tt = a * b * (1 - c);
                    txbTongTien.Text = "" + tt;
                }
                else
                {
                    int a = Convert.ToInt32(txbDonGia.Text);
                    int b = Convert.ToInt32(txbSL.Text);
                    c = float.Parse(txbGiamGia.Text) / 100;
                    float tt = a * b * (1 - c);
                    txbTongTien.Text = "" + tt;
                }

            }
            catch
            {

            }
        }
        private void btnThem_Click_1(object sender, EventArgs e)
        {
            string sql1 = "Insert into Hoadon values(N'" + txtmhd.Text + "','" + cmbLH.SelectedValue + "','" + (Convert.ToInt32(txbSL.Text)) + "','" + Convert.ToInt32(txbTongTien.Text) + "','" + txtmkh.Text + "',N'Chưa giao','" + dateTimePicker1.Text + "')";
            SqlCommand sqlCommand1 = new SqlCommand(sql1, conn);
            sqlCommand1.ExecuteNonQuery();
            try
            {
                string sql3 = "Insert into Khachhang values(N'" + txtmkh.Text + "',N'" + txttkh.Text + "',N'" + txbDiaChi.Text + "',N'" + txbSDT.Text + "','')";
                SqlCommand sqlCommand3 = new SqlCommand(sql3, conn);
                sqlCommand3.ExecuteNonQuery();
            }
            catch
            {

            }



            MessageBox.Show("Thêm thành công!!", "Thông Báo", buttons: MessageBoxButtons.OK, MessageBoxIcon.Information);
            string sql = "Select Soluong from CapNhatMatHang where MaMH='" + cmbLH.SelectedValue + "'";
            int Sl = 0;

            SqlCommand sqlCommand = new SqlCommand(sql, conn);
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
            if (sqlDataReader.Read())
            {
                Sl = sqlDataReader.GetInt32(0);
            }
            sqlDataReader.Close();
            conn.Open();
            ///
            string sql2 = "UPdate CapNhatMatHang set Soluong='" + (Sl - Convert.ToInt32(txbSL.Text)) + "' where MaMH='" + cmbLH.SelectedValue + "'";
            SqlCommand sqlCommand2 = new SqlCommand(sql2, conn);
            sqlCommand2.ExecuteNonQuery();
            FormLapHoaDon_Load(sender, e);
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
            exRange.Range["C2:E2"].Value = "HÓA ĐƠN BÁN HÀNG";
            // Biểu diễn thông tin chung của hóa đơn bán
            sql = "select CapNhatMatHang.MaMH,CapNhatMatHang.TenMH,CapNhatMatHang.Gia,Hoadon.Soluong,Hoadon.Tongtien from Hoadon,CapNhatMatHang where Hoadon.MaMH=CapNhatMatHang.MaMH and Hoadon.MaHD='" + txtmhd.Text + "'";
            SqlDataAdapter sqlCommand = new SqlDataAdapter(sql, conn);

            DataTable tblhd = new DataTable();
            sqlCommand.Fill(tblhd);
            exRange.Range["B4:C4"].MergeCells = true;
            exRange.Range["B4:C4"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["B4:C4"].Font.Bold = true;
            exRange.Range["B4:C4"].Value = "Mã hóa đơn: " + txtmhd.Text;
            exRange.Range["B5:C5"].MergeCells = true;
            exRange.Range["B5:C5"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.Range["B5:C5"].Font.Bold = true;
            exRange.Range["B5:C5"].Value = "Mã khách hàng: " + txtmkh.Text;

            //Tạo dòng tiêu đề bảng
            exRange.Range["A6:F6"].Font.Bold = true;
            exRange.Range["A6:F6"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["C6:F6"].ColumnWidth = 12;
            exRange.Range["B6:B6"].Value = "Mã mặt hàng";
            exRange.Range["C6:C6"].Value = "Tên mặt hàng";
            exRange.Range["D6:D6"].Value = "Đơn Giá";
            exRange.Range["E6:E6"].Value = "Số lượng";
            exRange.Range["F6:F6"].Value = "Thành tiền";

            for (hang = 0; hang < tblhd.Rows.Count; hang++)
            {
                //Điền số thứ tự vào cột 1 từ dòng 12

                for (cot = 0; cot < tblhd.Columns.Count; cot++)
                //Điền thông tin hàng từ cột thứ 2, dòng 12
                {
                    exSheet.Cells[cot + 2, hang + 7] = tblhd.Rows[hang][cot].ToString();

                }
            }
            string sql1 = "select Sum(Hoadon.Tongtien) from Hoadon,CapNhatMatHang where Hoadon.MaMH=CapNhatMatHang.MaMH and Hoadon.MaHD='" + txtmhd.Text + "'";
            int S = 0;
            SqlCommand sqlCommand1 = new SqlCommand(sql1, conn);
            SqlDataReader sqlDataReader = sqlCommand1.ExecuteReader(CommandBehavior.CloseConnection);
            if (sqlDataReader.Read())
            {
                S = Convert.ToInt32(sqlDataReader.GetValue(0).ToString());
            }
            sqlDataReader.Close();
            conn.Open();
            string b = "B" + (7 + hang) + ":" + "F" + (7 + hang);

            exRange.Range[b].MergeCells = true;
            exRange.Range[b].Font.Bold = true;
            exRange.Range[b].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignRight;
            exRange.Range[b].Value = "Tổng tiền: " + S;
            exApp.Visible = true;
        }

        private void dataGridViewLDH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtmhd.Text = dataGridViewLDH.CurrentRow.Cells[0].Value.ToString();
            txtmkh.Text = dataGridViewLDH.CurrentRow.Cells[4].Value.ToString();
        }

        private void btnX_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
