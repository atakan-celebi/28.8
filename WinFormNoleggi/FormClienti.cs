using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormNoleggi
{
    public partial class FormClienti : Form
    {
        public FormClienti()
        {
            InitializeComponent();
        }

        private void FormClienti_Load(object sender, EventArgs e)
        {
            aggiornaListbox();
        }
        public void aggiornaListbox()
        {
            listBox1.Items.Clear();
            foreach (var cliente in Form1.clienti)
            {
                listBox1.Items.Add(cliente);
            }
        }
    }
}
