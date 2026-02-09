using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CommittedCards
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dataSet1.card' table. You can move, or remove it, as needed.
            this.cardTableAdapter.Fill(this.dataSet1.card);

        }

        private void ADDtoolStripButton_Click(object sender, EventArgs e)
        {
            var form = new AddCardForm();
            form.ShowDialog();
        }

        private void SettingstoolStripButton_Click(object sender, EventArgs e)
        {
            var form = new SettingsForm();
            form.ShowDialog();
        }

        private void PrinttoolStripButton_Click(object sender, EventArgs e)
        {
            report1.Print();
        }
    }
}
