namespace zsebpenz_kiado
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnexit.Click += Btnexit_Click;
            btnadd.Click += Btnadd_Click;
        }

        private void Btnadd_Click(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void Btnexit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }

}
