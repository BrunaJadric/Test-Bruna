using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test_Bruna
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void spremi_Click(object sender, EventArgs e)
        {
            string Podatci= kategorija.Text + " " + iznos.Text + " " + datumdospijeća.Text + " " + placeno.Checked + " " + txtNapomena.Text;
            Admin.SaveBill(Podatci);
            MessageBox.Show("Račun spremljen!");
            kategorija.Text = "";
            iznos.Text = "";
            datumdospijeća.Text = "";
            placeno.Checked = false;
            txtNapomena.Text = "";
        }

        private void zatvori_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
