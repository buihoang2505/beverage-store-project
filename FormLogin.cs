using DoAnNhom5.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnNhom5
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            this.Load += FormLogin_Load;
            plOnLogin.MouseDown += plOnLogin_MouseDown;
        }
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        private void plOnLogin_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (e.Clicks == 1 && e.Y <= this.Height && e.Y >= 0)
                {
                    ReleaseCapture();
                    SendMessage(this.Handle, 0xA1, 0x2, 0);
                }
            }
        }
        private void FormLogin_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;

            // Create a rounded rectangle using a GraphicsPath
            GraphicsPath path = new GraphicsPath();
            int radius = 15; // Adjust this value to change the corner radius

            path.AddArc(0, 0, radius * 2, radius * 2, 180, 90);
            path.AddArc(this.Width - radius * 2, 0, radius * 2, radius * 2, 270, 90);
            path.AddArc(this.Width - radius * 2, this.Height - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(0, this.Height - radius * 2, radius * 2, radius * 2, 90, 90);

            // Set the form's region to the created path
            this.Region = new Region(path);
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        ModifyLogin modify = new ModifyLogin();
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userName = txbUserName.Text;
            string passWord = txbPassWord.Text;
            if (userName.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (passWord.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập mật khẩu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                string query = "Select * from DangNhap where TenDangNhap ='" + userName + "' and MatKhau = '" + passWord + "'";
                if (modify.Accounts(query).Count() != 0)
                {
                    this.Hide();
                    FormMain menu = new FormMain();
                    menu.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tên tài khoản hoặc mật khẩu không chính xác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        private void ckbShowPW_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbShowPW.Checked)
                txbPassWord.UseSystemPasswordChar = false;
            if (!ckbShowPW.Checked)
                txbPassWord.UseSystemPasswordChar = true;
        }

        private void lklbRegisted_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            FormRegisted registed = new FormRegisted();
            registed.ShowDialog();
        }

        private void lklbForgotPW_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            FormForgotPW ForgotPW = new FormForgotPW();
            ForgotPW.ShowDialog();
        }
    }
}
