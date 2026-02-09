using LibreriaNoleggio;
using System.Collections.ObjectModel;

namespace WinFormNoleggi
{
    public partial class Form1 : Form
    {
        public static Collection<Noleggio> noleggi = new Collection<Noleggio>();
        public static Collection<Veicolo> veicoli = new Collection<Veicolo>();
        public static Collection<Cliente> clienti = new Collection<Cliente>();
        public Form1()
        {
            InitializeComponent();
            //veicoli
            veicoli.Add(new Autovettura("7369129C", "Super Ultra PRO MAX", "Audi BobI edition", 40, 9));
            veicoli.Add(new Autovettura("73691C", "Super Ultra MAX", "Audi BobI edition", 50, 5));
            veicoli.Add(new Furgone("43GDFS34", "Renò", "Rossa", 30, 2000));
            veicoli.Add(new Furgone("43GDFS34", "Renò", "Rossa", 60, 2000));
            //clienti
            Cliente cliente = new Cliente("5437634546", "Mario", "Rossi");
            Cliente cliente2 = new Cliente("5437634", "Max", "Verstappen");
            Cliente cliente3 = new Cliente("5437634546", "Annibale", "Ronchi");
            Cliente cliente4 = new Cliente("5437634546", "Peter", "Parker");
            //noleggi

            noleggi.Add(new Noleggio("12334", DateTime.Now, 5, cliente, veicoli[0]));
            noleggi.Add(new Noleggio("3544", DateTime.Now, 10, cliente, veicoli[1]));
            noleggi.Add(new Noleggio("88934", DateTime.Now, 20, cliente, veicoli[2]));
            noleggi.Add(new Noleggio("32344", DateTime.Now, 2, cliente, veicoli[3]));
        }

        private void btnNoleggio2_Click(object sender, EventArgs e)
        {
            FormNoleggi noleggiFrom = new FormNoleggi();
            noleggiFrom.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnNoleggi_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            foreach (var noleggio in Form1.noleggi)
            {
                listBox1.Items.Add(noleggio);
            }
        }

        private void btnCliente2_Click(object sender, EventArgs e)
        {
            FormClienti clienteform = new FormClienti();
            clienteform.Show();
        }
    }
}
