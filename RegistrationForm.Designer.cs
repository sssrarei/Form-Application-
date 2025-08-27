namespace FormApplication
{
    partial class RegistrationForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegistrationForm));
            label4 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            txtPassword = new TextBox();
            label2 = new Label();
            txtUsername = new TextBox();
            btnRegister = new Button();
            label1 = new Label();
            txtLastname = new TextBox();
            label5 = new Label();
            txtFirstname = new TextBox();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Cursor = Cursors.Hand;
            label4.Font = new Font("Gadugi", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.OliveDrab;
            label4.Location = new Point(347, 586);
            label4.Name = "label4";
            label4.Size = new Size(145, 28);
            label4.TabIndex = 18;
            label4.Text = "CLICK HERE";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Gadugi", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.OliveDrab;
            label3.Location = new Point(69, 585);
            label3.Name = "label3";
            label3.Size = new Size(285, 28);
            label3.TabIndex = 17;
            label3.Text = "Already have an account?";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(148, 29);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(254, 166);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Gadugi", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(220, 410);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(287, 37);
            txtPassword.TabIndex = 14;
            txtPassword.TextChanged += textBox2_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Gadugi", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Desktop;
            label2.Location = new Point(52, 410);
            label2.Name = "label2";
            label2.Size = new Size(153, 28);
            label2.TabIndex = 13;
            label2.Text = "PASSWORD:";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Gadugi", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(220, 355);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(287, 37);
            txtUsername.TabIndex = 12;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = SystemColors.Menu;
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.Font = new Font("Gadugi", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.Location = new Point(220, 473);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(144, 65);
            btnRegister.TabIndex = 11;
            btnRegister.Text = "REGISTER";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Gadugi", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Desktop;
            label1.Location = new Point(53, 357);
            label1.Name = "label1";
            label1.Size = new Size(157, 28);
            label1.TabIndex = 10;
            label1.Text = "USERNAME: ";
            label1.Click += label1_Click;
            // 
            // txtLastname
            // 
            txtLastname.Font = new Font("Gadugi", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastname.Location = new Point(220, 303);
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(287, 37);
            txtLastname.TabIndex = 22;
            txtLastname.TextChanged += textBox3_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Gadugi", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.Desktop;
            label5.Location = new Point(53, 303);
            label5.Name = "label5";
            label5.Size = new Size(154, 28);
            label5.TabIndex = 21;
            label5.Text = "LAST NAME:";
            label5.Click += label5_Click;
            // 
            // txtFirstname
            // 
            txtFirstname.Font = new Font("Gadugi", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstname.Location = new Point(220, 251);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(287, 37);
            txtFirstname.TabIndex = 20;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Gadugi", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.Desktop;
            label6.Location = new Point(53, 253);
            label6.Name = "label6";
            label6.Size = new Size(161, 28);
            label6.TabIndex = 19;
            label6.Text = "FIRST NAME:";
            label6.Click += label6_Click;
            // 
            // RegistrationForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaShell;
            ClientSize = new Size(562, 665);
            Controls.Add(txtLastname);
            Controls.Add(label5);
            Controls.Add(txtFirstname);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(pictureBox1);
            Controls.Add(txtPassword);
            Controls.Add(label2);
            Controls.Add(txtUsername);
            Controls.Add(btnRegister);
            Controls.Add(label1);
            Name = "RegistrationForm";
            Text = "RegistrationForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private Label label3;
        private PictureBox pictureBox1;
        private TextBox txtPassword;
        private Label label2;
        private TextBox txtUsername;
        private Button btnRegister;
        private Label label1;
        private TextBox txtLastname;
        private Label label5;
        private TextBox txtFirstname;
        private Label label6;
    }
}