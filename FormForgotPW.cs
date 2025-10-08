using DoAnNhom5.Class;
using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnNhom5
{
    public partial class FormForgotPW : Form
    {
        public FormForgotPW()
        {
            InitializeComponent();
            labelKQ.Text = "";
        }
        ModifyLogin modify = new ModifyLogin();

        private void btnForgotPW_Click(object sender, EventArgs e)
        {
            string Email = txbEmail.Text;
            if (Email.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập tên đăng kí!");
            }
            else
            {
                string query = "Select * from DangNhap where Email = '" + Email + "'";
                if (modify.Accounts(query).Count != 0)
                {
                    labelKQ.ForeColor = Color.White;
                    labelKQ.Text = "PassWord: " + modify.Accounts(query)[0].Password;
                }
                else
                {
                    labelKQ.ForeColor = Color.Red;
                    labelKQ.Text = "Email chưa được đăng kí!";
                }
            }
        }
        private void btnExitLogin_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormLogin login = new FormLogin();
            login.ShowDialog();
            this.Close();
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
