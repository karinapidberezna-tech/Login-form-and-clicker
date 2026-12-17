using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LoginPasswordClickerCOOL
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            ClickButton.BackColor = Color.Transparent;
            ClickButton.FlatStyle = FlatStyle.Flat;
            ClickButton.FlatAppearance.BorderSize = 0;
            ClickButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
            ClickButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            ClickButton.Text = "";
            Dog1.Visible = false;
            Cat1.Visible = false;
            Cat2.Visible = false;
            Cat3.Visible = false;
            Cat4.Visible = false;
        }

        int clickCount = 0;

        private void ClickButton_Click(object sender, EventArgs e)
        {
            clickCount++;
            ClickLabel.Text = "Clicks:" + " " + clickCount;

            if (clickCount == 20)
            {
                Dog1.Visible = true;
            }
            else
            {
                Dog1.Visible = false;
            }

            if(clickCount == 40)
            {
                Cat1.Visible = true;
            }
            else
            {
                Cat1.Visible = false;
            }
            if (clickCount == 60)
            {
                Cat2.Visible = true;
            }
            else
            {
                Cat2.Visible = false;
            }
            if (clickCount == 80)
            {
                Cat3.Visible = true;
            }
            else
            {
                Cat3.Visible = false;
            }
            if (clickCount == 100)
            {
                Cat4.Visible = true;
            }
            else
            {
                Cat4.Visible = false;
            }
        }

        

    }

}
