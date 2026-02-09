using LibreriaNoleggio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormNoleggi
{
    public partial class FormNoleggi : Form
    {
        public FormNoleggi()
        {
            InitializeComponent();

        }
        private void btnAggiungi_Click(object sender, EventArgs e)
        {
            string? id = txtId.Text;
            int giorni = int.Parse(textBox1.Text);
            DateTime data = dateTimePicker1.Value;
            if (comboBox1.SelectedIndex == 0 || comboBox2.SelectedIndex == 0)
            {
                MessageBox.Show("inserire parametri validi");
            }
            Cliente c = Form1.clienti[comboBox1.SelectedIndex];
            Veicolo v = Form1.veicoli[comboBox2.SelectedIndex];
            Noleggio N = new Noleggio(id, data, giorni, c, v);
            Form1.noleggi.Add(N);
            aggiornaNoleggi();
        }
        public void aggiornaNoleggi()
        {
            listBox1.Items.Clear();
            foreach (var noleggio in Form1.noleggi)
            {
                listBox1.Items.Add(noleggio);
            }
            foreach (var cliente in Form1.clienti)
            {
                comboBox2.Items.Add(cliente);
            }
            foreach (var veicolo in Form1.veicoli)
            {
                comboBox2.Items.Add(veicolo);
            }
        }
        private void FormNoleggi_Load(object sender, EventArgs e)
        {
            aggiornaNoleggi();
        }

        private void btnRimuovi_Click(object sender, EventArgs e)
        {
            if(listBox1.SelectedIndex >= 0)
            {
                Form1.noleggi.Remove(Form1.noleggi[listBox1.SelectedIndex]);
                listBox1.Items.Remove(listBox1.SelectedIndex);
                aggiornaNoleggi();
            }
        }
    }
}
