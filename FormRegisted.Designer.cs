namespace DoAnNhom5
{
    partial class FormRegisted
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRegisted));
            panel1 = new Panel();
            txbEmail = new TextBox();
            lbEmail = new Label();
            lbConfirmPW = new Label();
            txbYourName = new TextBox();
            lbYourName = new Label();
            txbConfirmPW = new TextBox();
            lbPassWord = new Label();
            txbPassWord = new TextBox();
            lbUserName = new Label();
            txbUserName = new TextBox();
            btnRegisted = new Button();
            lbName = new Label();
            panel2 = new Panel();
            plOnLogin = new Panel();
            lbNameShop = new Label();
            btnExit = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            plOnLogin.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(txbEmail);
            panel1.Controls.Add(lbEmail);
            panel1.Controls.Add(lbConfirmPW);
            panel1.Controls.Add(txbYourName);
            panel1.Controls.Add(lbYourName);
            panel1.Controls.Add(txbConfirmPW);
            panel1.Controls.Add(lbPassWord);
            panel1.Controls.Add(txbPassWord);
            panel1.Controls.Add(lbUserName);
            panel1.Controls.Add(txbUserName);
            panel1.Location = new Point(22, 136);
            panel1.Name = "panel1";
            panel1.Size = new Size(467, 237);
            panel1.TabIndex = 0;
            // 
            // txbEmail
            // 
            txbEmail.BackColor = Color.LightSkyBlue;
            txbEmail.Location = new Point(168, 196);
            txbEmail.Name = "txbEmail";
            txbEmail.Size = new Size(269, 27);
            txbEmail.TabIndex = 14;
            // 
            // lbEmail
            // 
            lbEmail.AutoSize = true;
            lbEmail.ForeColor = Color.White;
            lbEmail.Location = new Point(22, 199);
            lbEmail.Name = "lbEmail";
            lbEmail.Size = new Size(49, 20);
            lbEmail.TabIndex = 13;
            lbEmail.Text = "Email:";
            // 
            // lbConfirmPW
            // 
            lbConfirmPW.AutoSize = true;
            lbConfirmPW.ForeColor = Color.White;
            lbConfirmPW.Location = new Point(22, 113);
            lbConfirmPW.Name = "lbConfirmPW";
            lbConfirmPW.Size = new Size(137, 20);
            lbConfirmPW.TabIndex = 12;
            lbConfirmPW.Text = "Xác nhận mật khẩu:";
            // 
            // txbYourName
            // 
            txbYourName.BackColor = Color.LightSkyBlue;
            txbYourName.Location = new Point(168, 154);
            txbYourName.Name = "txbYourName";
            txbYourName.Size = new Size(269, 27);
            txbYourName.TabIndex = 11;
            // 
            // lbYourName
            // 
            lbYourName.AutoSize = true;
            lbYourName.ForeColor = Color.White;
            lbYourName.Location = new Point(22, 157);
            lbYourName.Name = "lbYourName";
            lbYourName.Size = new Size(91, 20);
            lbYourName.TabIndex = 10;
            lbYourName.Text = "Tên của bạn:";
            // 
            // txbConfirmPW
            // 
            txbConfirmPW.BackColor = Color.LightSkyBlue;
            txbConfirmPW.Location = new Point(168, 110);
            txbConfirmPW.Name = "txbConfirmPW";
            txbConfirmPW.Size = new Size(269, 27);
            txbConfirmPW.TabIndex = 9;
            txbConfirmPW.UseSystemPasswordChar = true;
            // 
            // lbPassWord
            // 
            lbPassWord.AutoSize = true;
            lbPassWord.ForeColor = Color.White;
            lbPassWord.Location = new Point(22, 66);
            lbPassWord.Name = "lbPassWord";
            lbPassWord.Size = new Size(73, 20);
            lbPassWord.TabIndex = 8;
            lbPassWord.Text = "Mật khẩu:";
            // 
            // txbPassWord
            // 
            txbPassWord.BackColor = Color.LightSkyBlue;
            txbPassWord.Location = new Point(168, 63);
            txbPassWord.Name = "txbPassWord";
            txbPassWord.Size = new Size(269, 27);
            txbPassWord.TabIndex = 7;
            txbPassWord.UseSystemPasswordChar = true;
            // 
            // lbUserName
            // 
            lbUserName.AutoSize = true;
            lbUserName.ForeColor = Color.White;
            lbUserName.Location = new Point(22, 21);
            lbUserName.Name = "lbUserName";
            lbUserName.Size = new Size(110, 20);
            lbUserName.TabIndex = 6;
            lbUserName.Text = "Tên đăng nhập:";
            // 
            // txbUserName
            // 
            txbUserName.BackColor = Color.LightSkyBlue;
            txbUserName.Location = new Point(168, 18);
            txbUserName.Name = "txbUserName";
            txbUserName.Size = new Size(269, 27);
            txbUserName.TabIndex = 5;
            // 
            // btnRegisted
            // 
            btnRegisted.BackColor = Color.Transparent;
            btnRegisted.FlatAppearance.BorderColor = Color.White;
            btnRegisted.FlatAppearance.MouseDownBackColor = Color.Cyan;
            btnRegisted.FlatStyle = FlatStyle.Flat;
            btnRegisted.ForeColor = Color.White;
            btnRegisted.Location = new Point(135, 401);
            btnRegisted.Name = "btnRegisted";
            btnRegisted.Size = new Size(237, 60);
            btnRegisted.TabIndex = 5;
            btnRegisted.Text = "Đăng kí";
            btnRegisted.UseVisualStyleBackColor = false;
            btnRegisted.Click += btnRegisted_Click;
            // 
            // lbName
            // 
            lbName.AutoSize = true;
            lbName.BackColor = Color.Transparent;
            lbName.Font = new Font("Showcard Gothic", 19.8000011F);
            lbName.ForeColor = Color.White;
            lbName.Location = new Point(162, 67);
            lbName.Name = "lbName";
            lbName.Size = new Size(180, 43);
            lbName.TabIndex = 6;
            lbName.Text = "Registed";
            // 
            // panel2
            // 
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Controls.Add(plOnLogin);
            panel2.Controls.Add(lbName);
            panel2.Controls.Add(btnRegisted);
            panel2.Controls.Add(panel1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(518, 490);
            panel2.TabIndex = 7;
            // 
            // plOnLogin
            // 
            plOnLogin.BackColor = Color.FromArgb(10, 18, 80);
            plOnLogin.Controls.Add(lbNameShop);
            plOnLogin.Controls.Add(btnExit);
            plOnLogin.Dock = DockStyle.Top;
            plOnLogin.Location = new Point(0, 0);
            plOnLogin.Name = "plOnLogin";
            plOnLogin.Size = new Size(518, 39);
            plOnLogin.TabIndex = 7;
            // 
            // lbNameShop
            // 
            lbNameShop.AutoSize = true;
            lbNameShop.ForeColor = Color.White;
            lbNameShop.Location = new Point(12, 9);
            lbNameShop.Name = "lbNameShop";
            lbNameShop.Size = new Size(68, 20);
            lbNameShop.TabIndex = 2;
            lbNameShop.Text = "ĐĂNG KÍ";
            // 
            // btnExit
            // 
            btnExit.BackgroundImage = (Image)resources.GetObject("btnExit.BackgroundImage");
            btnExit.BackgroundImageLayout = ImageLayout.Center;
            btnExit.Dock = DockStyle.Right;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Location = new Point(474, 0);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(44, 39);
            btnExit.TabIndex = 7;
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // FormRegisted
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(518, 490);
            Controls.Add(panel2);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormRegisted";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormRegisted";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            plOnLogin.ResumeLayout(false);
            plOnLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnRegisted;
        private Label lbName;
        private TextBox txbEmail;
        private Label lbEmail;
        private Label lbConfirmPW;
        private TextBox txbYourName;
        private Label lbYourName;
        private TextBox txbConfirmPW;
        private Label lbPassWord;
        private TextBox txbPassWord;
        private Label lbUserName;
        private TextBox txbUserName;
        private Panel panel2;
        private Panel plOnLogin;
        private Label lbNameShop;
        private Button btnExit;
    }
}