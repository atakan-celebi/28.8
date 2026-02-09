
using LibreriaNoleggio;
using System.Collections.ObjectModel;
using System.Threading.Channels;
internal class Program
{
    private static void Main(string[] args)
    {
        //veicoli
        Veicolo veicolo = new Autovettura("7369129C","Super Ultra PRO MAX","Audi BobI edition",40,9);
        Veicolo veicolo2 = new Autovettura("73691C", "Super Ultra MAX", "Audi BobI edition", 50, 5);
        Furgone veicolo3 = new Furgone("43GDFS34", "Renò", "Rossa", 30, 2000);
        Furgone veicolo4 = new Furgone("43GDFS34", "Renò", "Rossa", 60, 2000);
        //clienti
        Cliente cliente = new Cliente("5437634546","Mario","Rossi");
        Cliente cliente2 = new Cliente("5437634", "Max", "Verstappen");
        Cliente cliente3 = new Cliente("5437634546", "Annibale", "Ronchi");
        Cliente cliente4 = new Cliente("5437634546", "Peter", "Parker");
        //noleggi
        Collection<Noleggio> noleggi = new Collection<Noleggio>();
        noleggi.Add(new Noleggio("12334", DateTime.Now, 5, cliente, veicolo));
        noleggi.Add(new Noleggio("3544", DateTime.Now, 10, cliente, veicolo));
        noleggi.Add(new Noleggio("88934", DateTime.Now, 20, cliente, veicolo));
        noleggi.Add(new Noleggio("32344", DateTime.Now, 2, cliente, veicolo));
        bool scelta = true;
        while (scelta)
        {
            Console.WriteLine("Inserisci:\n" +
                "1. Per vedere i noleggi \n" +
                "2. aggingere un noleggio\n" +
                "3. per rimuovere un noleggio\n" +
                "4. Per cercare un noleggio\n" +
                "5. per vedere quanto il totale incassato\n" +
                "Altro per uscire\n");
            int sceltaSwitch;
            while (!int.TryParse(Console.ReadLine(), out sceltaSwitch))
            {
                Console.WriteLine("Inserire un numero intero valido");
            }
            switch (sceltaSwitch)
            {
                case 1:
                    Console.WriteLine("lista dei noleggi:");
                    
                    foreach (var noleggio in noleggi)
                    {
                        Console.WriteLine(noleggio.ToString());
                        Console.WriteLine();
                    }
                    break;
                case 2:
                    AggiungiNoleggio(noleggi);
                    Console.WriteLine();
                    break;
                case 3:
                    Console.WriteLine("inserire ID del noleggio per rimuoverlo");
                    string? id = Console.ReadLine();
                    bool riuscito = false;
                    foreach (var noleggo in noleggi)
                    {
                        if(/*id == noleggo.idUnivoco*/ noleggo.idUnivoco.Contains(id))
                        {
                            noleggi.Remove(noleggo);
                            Console.WriteLine("Noleggio rimosso");
                            riuscito = true;
                        }
                    }
                    if(riuscito == false)
                    {
                        Console.WriteLine("noleggio non trovato");
                    }
                    riuscito = false;
                    Console.WriteLine();
                    break;
                case 4:
                    Console.WriteLine("inserire id del noleggio");
                    string? idNoleggio = Console.ReadLine();
                    foreach (var noleggo in noleggi)
                    {
                        if (idNoleggio == noleggo.idUnivoco)
                        {
                            Console.WriteLine(noleggo.ToString());
                        }
                    }
                    break;
                case 5:
                    Console.WriteLine("Totale incassato:");
                    float incassoTotale = 0;
                    foreach(var noleggio in noleggi) 
                    {
                        incassoTotale = incassoTotale + noleggio.costo;
                    }
                    Console.WriteLine(incassoTotale);
                    Console.WriteLine();
                    break;
                default:
                    scelta = false;
                    break;
            }
        }
    }
    public static void AggiungiNoleggio(Collection<Noleggio> noleggi)
    {
        Console.Write("ID noleggio: ");
        string id = Console.ReadLine();

        DateTime dataInizio;
        Console.Write("Data inizio (yyyy-mm-dd): ");
        while (!DateTime.TryParse(Console.ReadLine(), out dataInizio))
        {
            Console.Write("Data non valida, riprova: ");
        }

        int giorni;
        Console.Write("Giorni: ");
        while (!int.TryParse(Console.ReadLine(), out giorni) || giorni <= 0)
        {
            Console.Write("Numero giorni non valido, riprova: ");
        }

        Console.Write("Codice fiscale: ");
        string cf = Console.ReadLine();

        Console.Write("Nome: ");
        string nome = Console.ReadLine();

        Console.Write("Cognome: ");
        string cognome = Console.ReadLine();

        Cliente cliente = new Cliente(cf, nome, cognome);

        int tipoV;
        Console.Write("1-Autovettura  2-Furgone: ");
        while (!int.TryParse(Console.ReadLine(), out tipoV) || (tipoV != 1 && tipoV != 2))
        {
            Console.Write("Scelta non valida, inserisci 1 o 2: ");
        }

        Console.Write("Targa: ");
        string targa = Console.ReadLine();

        Console.Write("Tipo: ");
        string tipo = Console.ReadLine();

        Console.Write("Modello: ");
        string modello = Console.ReadLine();

        double tariffa;
        Console.Write("Tariffa giornaliera: ");
        while (!double.TryParse(Console.ReadLine(), out tariffa) || tariffa <= 0)
        {
            Console.Write("Tariffa non valida, riprova: ");
        }

        Veicolo veicolo;

        if (tipoV == 1)
        {
            int posti;
            Console.Write("Numero posti auto: ");
            while (!int.TryParse(Console.ReadLine(), out posti) || posti <= 0)
            {
                Console.Write("Numero posti non valido, riprova: ");
            }

            veicolo = new Autovettura(targa, tipo, modello, tariffa, posti);
        }
        else
        {
            int carico;
            Console.Write("Carico (kg): ");
            while (!int.TryParse(Console.ReadLine(), out carico) || carico <= 0)
            {
                Console.Write("Carico non valido, riprova: ");
            }

            veicolo = new Furgone(targa, tipo, modello, tariffa, carico);
        }

        float costo = (float)(tariffa * giorni);

        noleggi.Add(new Noleggio(id, dataInizio, giorni, cliente, veicolo));
    }
}
