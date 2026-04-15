namespace Dinalo_StudentRegistration
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StudentRegistration regform = new StudentRegistration();
            regform.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            StudentList infoform = new StudentList();
            infoform.Show();
        }
    }
}