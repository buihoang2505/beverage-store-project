using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic.Logging;
using DoAnNhom5.Class;

namespace DoAnNhom5
{
    public partial class FormRegisted : Form
    {
        public FormRegisted()
        {
            InitializeComponent();
        }
        public bool CheckAccount(string ac)
        {
            return Regex.IsMatch(ac, "^[a-zA-Z0-9]{3,20}$");
        }
        public bool CheckEmail(string em)
        {
            return Regex.IsMatch(em, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
        }
        ModifyLogin modify = new ModifyLogin();
        private void btnRegisted_Click(object sender, EventArgs e)
        {
            string registedUserName = txbUserName.Text;
            string registedPassWord = txbPassWord.Text;
            string registedConfirm = txbConfirmPW.Text;
            string registedName = txbYourName.Text;
            string registedEmail = txbEmail.Text;
            if (!CheckAccount(registedUserName))
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản dài từ 6-20 kí tự, với các kí tự chữ và số!");
                return;
            }
            if (!CheckAccount(registedPassWord))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu dài từ 6-20 kí tự, với các kí tự chữ và số!");
                return;
            }
            if (registedConfirm != registedPassWord)
            {
                MessageBox.Show("Vui lòng xác nhận mật khẩu chính xác!");
                return;
            }
            if (!CheckEmail(registedEmail))
            {
                MessageBox.Show("Vui lòng nhập email của bạn đúng yêu cầu!");
                return;
            }
            if (modify.Accounts("Select * from DangNhap where Email = '" + registedEmail + "'").Count != 0)
            {
                MessageBox.Show("Email người dùng đã được sử dụng, vui lòng sử dụng email khác!");
                return;
            }
            else
            {
                try
                {
                    string query = "Insert into DangNhap(TenDangNhap, MatKhau, Ten, Email) values ('" + registedUserName + "','" + registedPassWord + "','" + registedName + "','" + registedEmail + "')";
                    modify.Command(query);
                    if (MessageBox.Show("Đăng kí thành công! Bạn có muốn đăng nhập?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        this.Close();
                        FormLogin login = new FormLogin();
                        login.ShowDialog();
                    }
                }
                catch
                {
                    MessageBox.Show("Tên tài khoản này đã được đăng kí, vui lòng đăng kí tên tài khoản khác!");
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormLogin login = new FormLogin();
            login.ShowDialog();
            this.Close();
        }
    }
}
