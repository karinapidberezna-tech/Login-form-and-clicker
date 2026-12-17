namespace LoginPasswordClickerCOOL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void LoginBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void ConfirmButton_Click(object sender, EventArgs e)
        {
            if(LoginBox.Text == "Kari" && PasswordBox.Text == "34543")
            {
                Form2 form2 = new Form2();
                form2.Show();
                this.Hide();   
            }
            else
            {
                MessageBox.Show("Error! Try again.");
            }
        }
    }
}
