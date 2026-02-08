using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaNoleggio
{
    public class Autovettura : Veicolo
    {
        public int postoAuto { get; set; }

        public Autovettura(string targa, string tipo, string modello, double tariffa, int postoAuto)
            : base(targa, tipo, modello, tariffa)
        {
            this.postoAuto = postoAuto;
        }
        public override string ToString()
        {
            return $"Targa: {targa},tipo: {tipo},modello: {modello},tariffa: {tariffaGiornaliera},posti: {postoAuto}";
        }
    }
}
