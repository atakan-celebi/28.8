using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaNoleggio
{
    public class Noleggio
    {
        public string? idUnivoco { get; set; }
        public DateTime inizioNoleggio { get; set; }
        public int giorni { get; set; }
        public float costo { get; set; } 
        public Cliente? clienti { get; set; }
        public Veicolo? veicolo { get; set; }

        public Noleggio(string IdUnivoco, DateTime InizioNoleggio, int Giorni, Cliente Cliente, Veicolo Veicolo)
        {
            idUnivoco = IdUnivoco;
            inizioNoleggio = InizioNoleggio;
            giorni = Giorni;
            clienti = Cliente;
            veicolo = Veicolo;
            costo = (float)veicolo.tariffaGiornaliera * giorni;
        }
        public override string ToString()
        {
            return
                "ID univoco: " + idUnivoco + "\n" +
                "Inizio noleggio: " + inizioNoleggio + "\n" +
                "Giorni: " + giorni + "\n" +
                "Costo: " + costo + "  euro\n" +
                "Cliente: " + clienti + "\n" +
                "Veicolo: " + veicolo;
        }
        
    }
}
