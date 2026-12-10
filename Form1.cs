namespace zsebpenz_kiado
{
    public partial class Form1 : Form
    {
        public Form1()
        {
           
            InitializeComponent();
            btnexit.Click += Btnexit_Click;
            btnadd.Click += Btnadd_Click;
            btnnewweek.Click += Btnnewweek_Click;
        }

        private void Btnnewweek_Click(object? sender, EventArgs e)
        {
            lbxexpenses.Items.Clear();
            spent = 0;
            foodspent = 0;
            left = (int)nudbugdet.Value;
            lblremaining.Text = $"maradt: {left}";
            lblspent.Text = $"elköltve: {spent}";
            lblcount.Text = $"kiadások száma: {lbxexpenses.Items.Count}";
            lblfood.Text = $"ebből étel: {foodspent}";
        }

        private void Btnadd_Click(object? sender, EventArgs e)
        {
            if (cbcategory.SelectedItem == null) 
            {
                MessageBox.Show("Kérlek adj meg legalább egy kategóriát a kiadásokhoz!", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }
            
            string row = $"{nudbugdet.Value}; {tbname.Text}; {nudamount.Value}; {cbcategory.SelectedItem?.ToString()}";
            lbxexpenses.Items.Add(row);
            spent += (int)nudamount.Value;
            left = (int)nudbugdet.Value - spent;
            lblremaining.Text = $"maradt: {left}";
            lblspent.Text = $"elköltve: {spent}";
            lblcount.Text = $"kiadások száma: {lbxexpenses.Items.Count}";
            if (cbcategory.SelectedItem?.ToString() == "étel")
            {
                foodspent += (int)nudamount.Value;
                lblfood.Text = $"ebből étel: {foodspent}";
            }

        }

        private void Btnexit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        public int left;
        public int spent = 0;
        public int foodspent = 0;
    }
}