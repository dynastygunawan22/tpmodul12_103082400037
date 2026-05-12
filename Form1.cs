using System;
using System.Windows.Forms;

namespace tpmodul12_103082400037
{
    public partial class Form1 : Form
    {
        private readonly Bilangan bilangan = new Bilangan();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtInput.Text.Trim(), out int angka))
            {
                lblHasil.Text = "Input tidak valid";
                return;
            }

            lblHasil.Text = bilangan.CariTandaBilangan(angka);
        }
    }
}
