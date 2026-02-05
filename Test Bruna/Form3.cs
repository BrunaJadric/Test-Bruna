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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void pretrazi_Click(object sender, EventArgs e)
        {
            string kriterij = napomenaILIkategorija.Text;
            List<string> rezultati = Admin.SearchByCategoryOrNote(kriterij);
            lstBills.Items.Clear();
            foreach (string podatci in rezultati)
            {
                lstBills.Items.Add(podatci);
            }
        }

        private void osvjezi_Click(object sender, EventArgs e)
        {
            List<string> SviRačuni = Admin.GetAllAsStrings();
            lstBills.Items.Clear();
            foreach (string podatci in SviRačuni)
            {
                lstBills.Items.Add(podatci);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lstBills_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lstBills_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            MessageBox.Show(lstBills.SelectedItem.ToString());
        }
    }
}
