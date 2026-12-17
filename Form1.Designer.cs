namespace LoginPasswordClickerCOOL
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
            WelcomeText = new Label();
            LoginBox = new TextBox();
            PasswordBox = new TextBox();
            LoginLabel = new Label();
            PasswordLabel = new Label();
            pictureBox1 = new PictureBox();
            ConfirmButton = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // WelcomeText
            // 
            WelcomeText.AutoSize = true;
            WelcomeText.BackColor = SystemColors.GrayText;
            WelcomeText.Font = new Font("Showcard Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            WelcomeText.ForeColor = SystemColors.Control;
            WelcomeText.Location = new Point(25, 9);
            WelcomeText.Name = "WelcomeText";
            WelcomeText.Size = new Size(692, 35);
            WelcomeText.TabIndex = 0;
            WelcomeText.Text = "Welcome! Enter your login and password";
            // 
            // LoginBox
            // 
            LoginBox.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            LoginBox.Location = new Point(220, 107);
            LoginBox.Name = "LoginBox";
            LoginBox.Size = new Size(300, 44);
            LoginBox.TabIndex = 1;
            LoginBox.TextChanged += LoginBox_TextChanged;
            // 
            // PasswordBox
            // 
            PasswordBox.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            PasswordBox.Location = new Point(220, 214);
            PasswordBox.Name = "PasswordBox";
            PasswordBox.Size = new Size(300, 44);
            PasswordBox.TabIndex = 2;
            // 
            // LoginLabel
            // 
            LoginLabel.AutoSize = true;
            LoginLabel.BackColor = SystemColors.ControlDarkDark;
            LoginLabel.Font = new Font("Showcard Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LoginLabel.ForeColor = SystemColors.Control;
            LoginLabel.Location = new Point(25, 116);
            LoginLabel.Name = "LoginLabel";
            LoginLabel.Size = new Size(94, 29);
            LoginLabel.TabIndex = 3;
            LoginLabel.Text = "Login:";
            // 
            // PasswordLabel
            // 
            PasswordLabel.AutoSize = true;
            PasswordLabel.BackColor = SystemColors.ControlDarkDark;
            PasswordLabel.Font = new Font("Showcard Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            PasswordLabel.ForeColor = SystemColors.Control;
            PasswordLabel.Location = new Point(25, 223);
            PasswordLabel.Name = "PasswordLabel";
            PasswordLabel.Size = new Size(157, 29);
            PasswordLabel.TabIndex = 4;
            PasswordLabel.Text = "Password:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(578, 73);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 125);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // ConfirmButton
            // 
            ConfirmButton.BackColor = Color.OliveDrab;
            ConfirmButton.Font = new Font("Showcard Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ConfirmButton.ForeColor = SystemColors.Control;
            ConfirmButton.Location = new Point(275, 315);
            ConfirmButton.Name = "ConfirmButton";
            ConfirmButton.Size = new Size(190, 40);
            ConfirmButton.TabIndex = 6;
            ConfirmButton.Text = "Confirm";
            ConfirmButton.UseVisualStyleBackColor = false;
            ConfirmButton.Click += ConfirmButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(729, 408);
            Controls.Add(ConfirmButton);
            Controls.Add(pictureBox1);
            Controls.Add(PasswordLabel);
            Controls.Add(LoginLabel);
            Controls.Add(PasswordBox);
            Controls.Add(LoginBox);
            Controls.Add(WelcomeText);
            Name = "Form1";
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label WelcomeText;
        private TextBox LoginBox;
        private TextBox PasswordBox;
        private Label LoginLabel;
        private Label PasswordLabel;
        private PictureBox pictureBox1;
        private Button ConfirmButton;
    }
}
