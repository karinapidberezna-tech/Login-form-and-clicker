namespace LoginPasswordClickerCOOL
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            ClickButton = new Button();
            ClickLabel = new Label();
            Dog1 = new PictureBox();
            Cat1 = new PictureBox();
            Cat2 = new PictureBox();
            Cat3 = new PictureBox();
            Cat4 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)Dog1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Cat1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Cat2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Cat3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Cat4).BeginInit();
            SuspendLayout();
            // 
            // ClickButton
            // 
            ClickButton.Location = new Point(448, 136);
            ClickButton.Name = "ClickButton";
            ClickButton.Size = new Size(200, 200);
            ClickButton.TabIndex = 0;
            ClickButton.UseVisualStyleBackColor = true;
            ClickButton.Click += ClickButton_Click;
            // 
            // ClickLabel
            // 
            ClickLabel.AutoSize = true;
            ClickLabel.BackColor = SystemColors.ControlDarkDark;
            ClickLabel.Font = new Font("Showcard Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ClickLabel.ForeColor = SystemColors.Control;
            ClickLabel.Location = new Point(100, 153);
            ClickLabel.Name = "ClickLabel";
            ClickLabel.Size = new Size(151, 35);
            ClickLabel.TabIndex = 1;
            ClickLabel.Text = "Clicks: 0";
            // 
            // Dog1
            // 
            Dog1.BackgroundImage = (Image)resources.GetObject("Dog1.BackgroundImage");
            Dog1.Location = new Point(0, -7);
            Dog1.Name = "Dog1";
            Dog1.Size = new Size(430, 460);
            Dog1.TabIndex = 2;
            Dog1.TabStop = false;
            // 
            // Cat1
            // 
            Cat1.BackgroundImage = (Image)resources.GetObject("Cat1.BackgroundImage");
            Cat1.Location = new Point(0, -7);
            Cat1.Name = "Cat1";
            Cat1.Size = new Size(430, 460);
            Cat1.TabIndex = 3;
            Cat1.TabStop = false;
            // 
            // Cat2
            // 
            Cat2.BackgroundImage = (Image)resources.GetObject("Cat2.BackgroundImage");
            Cat2.Location = new Point(0, -7);
            Cat2.Name = "Cat2";
            Cat2.Size = new Size(430, 460);
            Cat2.TabIndex = 4;
            Cat2.TabStop = false;
            // 
            // Cat3
            // 
            Cat3.BackgroundImage = (Image)resources.GetObject("Cat3.BackgroundImage");
            Cat3.Location = new Point(0, -7);
            Cat3.Name = "Cat3";
            Cat3.Size = new Size(430, 460);
            Cat3.TabIndex = 5;
            Cat3.TabStop = false;
            // 
            // Cat4
            // 
            Cat4.BackgroundImage = (Image)resources.GetObject("Cat4.BackgroundImage");
            Cat4.Location = new Point(0, -7);
            Cat4.Name = "Cat4";
            Cat4.Size = new Size(430, 460);
            Cat4.TabIndex = 6;
            Cat4.TabStop = false;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(731, 450);
            Controls.Add(Cat4);
            Controls.Add(Cat3);
            Controls.Add(Cat2);
            Controls.Add(Cat1);
            Controls.Add(Dog1);
            Controls.Add(ClickLabel);
            Controls.Add(ClickButton);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)Dog1).EndInit();
            ((System.ComponentModel.ISupportInitialize)Cat1).EndInit();
            ((System.ComponentModel.ISupportInitialize)Cat2).EndInit();
            ((System.ComponentModel.ISupportInitialize)Cat3).EndInit();
            ((System.ComponentModel.ISupportInitialize)Cat4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ClickButton;
        private Label ClickLabel;
        private PictureBox Dog1;
        private PictureBox Cat1;
        private PictureBox Cat2;
        private PictureBox Cat3;
        private PictureBox Cat4;
    }
}