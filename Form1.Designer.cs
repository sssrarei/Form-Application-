namespace FormApplication
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            btnLogin = new Button();
            txtUsername = new TextBox();
            label2 = new Label();
            txtPassword = new TextBox();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            clickable = new Label();
            chkShowPassword = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Gadugi", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Desktop;
            label1.Location = new Point(62, 232);
            label1.Name = "label1";
            label1.Size = new Size(157, 28);
            label1.TabIndex = 0;
            label1.Text = "USERNAME: ";
            label1.Click += label1_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = SystemColors.Menu;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Font = new Font("Gadugi", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(212, 372);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(144, 63);
            btnLogin.TabIndex = 1;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += button1_Click;
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Gadugi", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(212, 230);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(260, 37);
            txtUsername.TabIndex = 2;
            txtUsername.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Gadugi", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Desktop;
            label2.Location = new Point(62, 280);
            label2.Name = "label2";
            label2.Size = new Size(153, 28);
            label2.TabIndex = 3;
            label2.Text = "PASSWORD:";
            label2.Click += label2_Click;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Gadugi", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(212, 278);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(260, 37);
            txtPassword.TabIndex = 4;
            txtPassword.TextChanged += textBox2_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(156, 30);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(254, 166);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Gadugi", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.OliveDrab;
            label3.Location = new Point(52, 456);
            label3.Name = "label3";
            label3.Size = new Size(316, 28);
            label3.TabIndex = 7;
            label3.Text = "You don't have an account? ";
            label3.Click += label3_Click;
            // 
            // clickable
            // 
            clickable.AutoSize = true;
            clickable.Cursor = Cursors.Hand;
            clickable.Font = new Font("Gadugi", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            clickable.ForeColor = Color.OliveDrab;
            clickable.Location = new Point(352, 456);
            clickable.Name = "clickable";
            clickable.Size = new Size(145, 28);
            clickable.TabIndex = 9;
            clickable.Text = "CLICK HERE";
            clickable.Click += label4_Click;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Cursor = Cursors.Hand;
            chkShowPassword.Font = new Font("Gadugi", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShowPassword.Location = new Point(310, 325);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(161, 25);
            chkShowPassword.TabIndex = 6;
            chkShowPassword.Text = "Show Password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaShell;
            ClientSize = new Size(532, 517);
            Controls.Add(clickable);
            Controls.Add(label3);
            Controls.Add(chkShowPassword);
            Controls.Add(pictureBox1);
            Controls.Add(txtPassword);
            Controls.Add(label2);
            Controls.Add(txtUsername);
            Controls.Add(btnLogin);
            Controls.Add(label1);
            Name = "Form1";
            Text = "LOGIN FORM";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnLogin;
        private TextBox txtUsername;
        private Label label2;
        private TextBox txtPassword;
        private PictureBox pictureBox1;
        private Label label3;
        private Label clickable;
        private CheckBox chkShowPassword;
    }
}
