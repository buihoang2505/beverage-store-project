namespace DoAnNhom5
{
    partial class FormLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            plOnLogin = new Panel();
            lbNameShop = new Label();
            btnExit = new Button();
            lbName = new Label();
            btnLogin = new Button();
            txbUserName = new TextBox();
            plLogin = new Panel();
            ckbShowPW = new CheckBox();
            lklbRegisted = new LinkLabel();
            lklbForgotPW = new LinkLabel();
            picPassWord = new PictureBox();
            picUserName = new PictureBox();
            txbPassWord = new TextBox();
            lbPassWord = new Label();
            lbUserName = new Label();
            pictureBox1 = new PictureBox();
            plOnLogin.SuspendLayout();
            plLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPassWord).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picUserName).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // plOnLogin
            // 
            plOnLogin.BackColor = Color.FromArgb(10, 18, 80);
            plOnLogin.Controls.Add(lbNameShop);
            plOnLogin.Controls.Add(btnExit);
            plOnLogin.Dock = DockStyle.Top;
            plOnLogin.Location = new Point(0, 0);
            plOnLogin.Margin = new Padding(4, 4, 4, 4);
            plOnLogin.Name = "plOnLogin";
            plOnLogin.Size = new Size(1308, 49);
            plOnLogin.TabIndex = 0;
            plOnLogin.MouseDown += plOnLogin_MouseDown;
            // 
            // lbNameShop
            // 
            lbNameShop.AutoSize = true;
            lbNameShop.ForeColor = Color.White;
            lbNameShop.Location = new Point(15, 11);
            lbNameShop.Margin = new Padding(4, 0, 4, 0);
            lbNameShop.Name = "lbNameShop";
            lbNameShop.Size = new Size(286, 25);
            lbNameShop.TabIndex = 2;
            lbNameShop.Text = "CỬA HÀNG BÁN NƯỚC GIẢI KHÁT";
            // 
            // btnExit
            // 
            btnExit.BackgroundImage = (Image)resources.GetObject("btnExit.BackgroundImage");
            btnExit.BackgroundImageLayout = ImageLayout.Center;
            btnExit.Dock = DockStyle.Right;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Location = new Point(1253, 0);
            btnExit.Margin = new Padding(4, 4, 4, 4);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(55, 49);
            btnExit.TabIndex = 7;
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lbName
            // 
            lbName.Font = new Font("Showcard Gothic", 19.8000011F);
            lbName.ForeColor = Color.White;
            lbName.Location = new Point(176, 32);
            lbName.Margin = new Padding(4, 0, 4, 0);
            lbName.Name = "lbName";
            lbName.Size = new Size(149, 54);
            lbName.TabIndex = 1;
            lbName.Text = "Login";
            // 
            // btnLogin
            // 
            btnLogin.FlatAppearance.BorderColor = Color.White;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.Cyan;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(114, 322);
            btnLogin.Margin = new Padding(4, 4, 4, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(296, 75);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // txbUserName
            // 
            txbUserName.BackColor = Color.LightSkyBlue;
            txbUserName.Location = new Point(114, 149);
            txbUserName.Margin = new Padding(4, 4, 4, 4);
            txbUserName.Name = "txbUserName";
            txbUserName.Size = new Size(335, 31);
            txbUserName.TabIndex = 1;
            // 
            // plLogin
            // 
            plLogin.Anchor = AnchorStyles.Left;
            plLogin.BackColor = Color.Transparent;
            plLogin.Controls.Add(ckbShowPW);
            plLogin.Controls.Add(lklbRegisted);
            plLogin.Controls.Add(lklbForgotPW);
            plLogin.Controls.Add(picPassWord);
            plLogin.Controls.Add(picUserName);
            plLogin.Controls.Add(txbPassWord);
            plLogin.Controls.Add(lbPassWord);
            plLogin.Controls.Add(lbUserName);
            plLogin.Controls.Add(btnLogin);
            plLogin.Controls.Add(lbName);
            plLogin.Controls.Add(txbUserName);
            plLogin.Location = new Point(65, 152);
            plLogin.Margin = new Padding(4, 4, 4, 4);
            plLogin.Name = "plLogin";
            plLogin.Size = new Size(504, 452);
            plLogin.TabIndex = 4;
            // 
            // ckbShowPW
            // 
            ckbShowPW.AutoSize = true;
            ckbShowPW.ForeColor = Color.White;
            ckbShowPW.Location = new Point(274, 285);
            ckbShowPW.Margin = new Padding(4, 4, 4, 4);
            ckbShowPW.Name = "ckbShowPW";
            ckbShowPW.Size = new Size(178, 29);
            ckbShowPW.TabIndex = 3;
            ckbShowPW.Text = "Hiển thị mật khẩu";
            ckbShowPW.UseVisualStyleBackColor = true;
            ckbShowPW.CheckedChanged += ckbShowPW_CheckedChanged;
            // 
            // lklbRegisted
            // 
            lklbRegisted.AutoSize = true;
            lklbRegisted.ForeColor = Color.White;
            lklbRegisted.LinkColor = Color.WhiteSmoke;
            lklbRegisted.Location = new Point(286, 415);
            lklbRegisted.Margin = new Padding(4, 0, 4, 0);
            lklbRegisted.Name = "lklbRegisted";
            lklbRegisted.Size = new Size(119, 25);
            lklbRegisted.TabIndex = 6;
            lklbRegisted.TabStop = true;
            lklbRegisted.Text = "Tạo tài khoản";
            lklbRegisted.LinkClicked += lklbRegisted_LinkClicked;
            // 
            // lklbForgotPW
            // 
            lklbForgotPW.AutoSize = true;
            lklbForgotPW.ForeColor = Color.White;
            lklbForgotPW.LinkColor = Color.WhiteSmoke;
            lklbForgotPW.Location = new Point(114, 415);
            lklbForgotPW.Margin = new Padding(4, 0, 4, 0);
            lklbForgotPW.Name = "lklbForgotPW";
            lklbForgotPW.Size = new Size(142, 25);
            lklbForgotPW.TabIndex = 5;
            lklbForgotPW.TabStop = true;
            lklbForgotPW.Text = "Quên mật khẩu?";
            lklbForgotPW.LinkClicked += lklbForgotPW_LinkClicked;
            // 
            // picPassWord
            // 
            picPassWord.Image = (Image)resources.GetObject("picPassWord.Image");
            picPassWord.Location = new Point(36, 215);
            picPassWord.Margin = new Padding(4, 4, 4, 4);
            picPassWord.Name = "picPassWord";
            picPassWord.Size = new Size(70, 62);
            picPassWord.TabIndex = 8;
            picPassWord.TabStop = false;
            // 
            // picUserName
            // 
            picUserName.BackColor = Color.Transparent;
            picUserName.Image = (Image)resources.GetObject("picUserName.Image");
            picUserName.Location = new Point(36, 120);
            picUserName.Margin = new Padding(4, 4, 4, 4);
            picUserName.Name = "picUserName";
            picUserName.Size = new Size(70, 62);
            picUserName.TabIndex = 7;
            picUserName.TabStop = false;
            // 
            // txbPassWord
            // 
            txbPassWord.BackColor = Color.LightSkyBlue;
            txbPassWord.Location = new Point(114, 244);
            txbPassWord.Margin = new Padding(4, 4, 4, 4);
            txbPassWord.Name = "txbPassWord";
            txbPassWord.Size = new Size(335, 31);
            txbPassWord.TabIndex = 2;
            txbPassWord.UseSystemPasswordChar = true;
            // 
            // lbPassWord
            // 
            lbPassWord.AutoSize = true;
            lbPassWord.ForeColor = Color.White;
            lbPassWord.Location = new Point(114, 215);
            lbPassWord.Margin = new Padding(4, 0, 4, 0);
            lbPassWord.Name = "lbPassWord";
            lbPassWord.Size = new Size(86, 25);
            lbPassWord.TabIndex = 5;
            lbPassWord.Text = "Mật khẩu";
            // 
            // lbUserName
            // 
            lbUserName.AutoSize = true;
            lbUserName.ForeColor = Color.White;
            lbUserName.Location = new Point(114, 120);
            lbUserName.Margin = new Padding(4, 0, 4, 0);
            lbUserName.Name = "lbUserName";
            lbUserName.Size = new Size(129, 25);
            lbUserName.TabIndex = 4;
            lbUserName.Text = "Tên đăng nhập";
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 49);
            pictureBox1.Margin = new Padding(4, 4, 4, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1308, 660);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(1308, 709);
            Controls.Add(plLogin);
            Controls.Add(pictureBox1);
            Controls.Add(plOnLogin);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 4, 4, 4);
            Name = "FormLogin";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập";
            plOnLogin.ResumeLayout(false);
            plOnLogin.PerformLayout();
            plLogin.ResumeLayout(false);
            plLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPassWord).EndInit();
            ((System.ComponentModel.ISupportInitialize)picUserName).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel plOnLogin;
        private Button btnExit;
        private Label lbNameShop;
        private Label lbName;
        private Button btnLogin;
        private TextBox txbUserName;
        private Panel plLogin;
        private Label lbPassWord;
        private Label lbUserName;
        private PictureBox picPassWord;
        private PictureBox picUserName;
        private TextBox txbPassWord;
        private LinkLabel lklbRegisted;
        private LinkLabel lklbForgotPW;
        private PictureBox pictureBox1;
        private CheckBox ckbShowPW;
    }
}