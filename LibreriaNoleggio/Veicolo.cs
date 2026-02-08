using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaNoleggio
{
    public abstract class Veicolo
    {
        public string? targa { get; set; }
        public string? tipo { get; set; }
        public string? modello { get; set; }
        public double tariffaGiornaliera { get; set; }
        public Veicolo(string Targa,string Tipo,string Modello,double Tariffa)
        {
            targa = Targa;
            tipo = Tipo;
            modello = Modello;
            tariffaGiornaliera = Tariffa;
        }
    }
}
