namespace GUI_Project_Modul3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string namaPraktikan = txtInput.Text;

            if (!string.IsNullOrEmpty(namaPraktikan))
            {
                lblOutput.Text = "Halo " + namaPraktikan;
            }
            else
            {
                lblOutput.Text = "Silakan masukkan nama!";
            }
        }
    }
}
