namespace DoAnNhom5
{
    partial class FormForgotPW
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormForgotPW));
            plOnLogin = new Panel();
            lbNameShop = new Label();
            btnExit = new Button();
            lbName = new Label();
            panel1 = new Panel();
            labelKQ = new Label();
            txbEmail = new TextBox();
            lbEmail = new Label();
            btnForgotPW = new Button();
            panel2 = new Panel();
            plOnLogin.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // plOnLogin
            // 
            plOnLogin.BackColor = Color.FromArgb(10, 18, 80);
            plOnLogin.Controls.Add(lbNameShop);
            plOnLogin.Controls.Add(btnExit);
            plOnLogin.Dock = DockStyle.Top;
            plOnLogin.Location = new Point(0, 0);
            plOnLogin.Name = "plOnLogin";
            plOnLogin.Size = new Size(500, 39);
            plOnLogin.TabIndex = 8;
            // 
            // lbNameShop
            // 
            lbNameShop.AutoSize = true;
            lbNameShop.ForeColor = Color.White;
            lbNameShop.Location = new Point(12, 9);
            lbNameShop.Name = "lbNameShop";
            lbNameShop.Size = new Size(128, 20);
            lbNameShop.TabIndex = 2;
            lbNameShop.Text = "QUÊN MẬT KHẨU";
            // 
            // btnExit
            // 
            btnExit.BackgroundImage = (Image)resources.GetObject("btnExit.BackgroundImage");
            btnExit.BackgroundImageLayout = ImageLayout.Center;
            btnExit.Dock = DockStyle.Right;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Location = new Point(456, 0);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(44, 39);
            btnExit.TabIndex = 7;
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lbName
            // 
            lbName.AutoSize = true;
            lbName.BackColor = Color.Transparent;
            lbName.Font = new Font("Showcard Gothic", 19.8000011F);
            lbName.ForeColor = Color.White;
            lbName.Location = new Point(141, 63);
            lbName.Name = "lbName";
            lbName.Size = new Size(213, 43);
            lbName.TabIndex = 9;
            lbName.Text = "ForgotPW";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(labelKQ);
            panel1.Controls.Add(txbEmail);
            panel1.Controls.Add(lbEmail);
            panel1.Location = new Point(75, 140);
            panel1.Name = "panel1";
            panel1.Size = new Size(336, 163);
            panel1.TabIndex = 10;
            // 
            // labelKQ
            // 
            labelKQ.AutoSize = true;
            labelKQ.ForeColor = Color.White;
            labelKQ.Location = new Point(26, 94);
            labelKQ.Name = "labelKQ";
            labelKQ.Size = new Size(149, 20);
            labelKQ.TabIndex = 17;
            labelKQ.Text = "Mật khẩu của bạn là: ";
            // 
            // txbEmail
            // 
            txbEmail.BackColor = Color.LightSkyBlue;
            txbEmail.Location = new Point(95, 41);
            txbEmail.Name = "txbEmail";
            txbEmail.Size = new Size(225, 27);
            txbEmail.TabIndex = 16;
            // 
            // lbEmail
            // 
            lbEmail.AutoSize = true;
            lbEmail.ForeColor = Color.White;
            lbEmail.Location = new Point(26, 44);
            lbEmail.Name = "lbEmail";
            lbEmail.Size = new Size(49, 20);
            lbEmail.TabIndex = 15;
            lbEmail.Text = "Email:";
            // 
            // btnForgotPW
            // 
            btnForgotPW.BackColor = Color.Transparent;
            btnForgotPW.FlatAppearance.BorderColor = Color.White;
            btnForgotPW.FlatAppearance.MouseDownBackColor = Color.Cyan;
            btnForgotPW.FlatStyle = FlatStyle.Flat;
            btnForgotPW.ForeColor = Color.White;
            btnForgotPW.Location = new Point(130, 339);
            btnForgotPW.Name = "btnForgotPW";
            btnForgotPW.Size = new Size(237, 60);
            btnForgotPW.TabIndex = 11;
            btnForgotPW.Text = "Tìm mật khẩu";
            btnForgotPW.UseVisualStyleBackColor = false;
            btnForgotPW.Click += btnForgotPW_Click;
            // 
            // panel2
            // 
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.BackgroundImageLayout = ImageLayout.Stretch;
            panel2.Controls.Add(lbName);
            panel2.Controls.Add(btnForgotPW);
            panel2.Controls.Add(panel1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(500, 443);
            panel2.TabIndex = 12;
            // 
            // FormForgotPW
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(500, 443);
            Controls.Add(plOnLogin);
            Controls.Add(panel2);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormForgotPW";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormForgotPW";
            plOnLogin.ResumeLayout(false);
            plOnLogin.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel plOnLogin;
        private Label lbNameShop;
        private Button btnExit;
        private Label lbName;
        private Panel panel1;
        private Button btnForgotPW;
        private Label labelKQ;
        private TextBox txbEmail;
        private Label lbEmail;
        private Panel panel2;
    }
}