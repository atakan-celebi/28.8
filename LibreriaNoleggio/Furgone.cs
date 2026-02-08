using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaNoleggio
{
    public class Furgone : Veicolo
    {
        public int caricoKg {  get; set; }
        public Furgone(string targa, string tipo, string modello, double tariffa, int CaricoKG)
            : base(targa, tipo, modello, tariffa)
        {
            this.caricoKg = CaricoKG;
        }
        public override string ToString()
        {
            return $"Targa: {targa},tipo: {tipo},modello: {modello},tariffa: {tariffaGiornaliera},carico:{caricoKg}";
        }
    }
}
