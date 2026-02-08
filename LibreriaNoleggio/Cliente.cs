using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaNoleggio
{
    public class Cliente
    {
        public string? codiceFiscale { get; set; }
        public string? nome { get; set; }
        public string? cognome { get; set; }
        public Cliente(string CodiceFiscale, string Nome,string Cognome)
        {
            codiceFiscale = CodiceFiscale;
            nome = Nome;
            cognome = Cognome;
        }
        public override string ToString()
        {
            return $"Codice fiscale: {codiceFiscale}, Nome: {nome}, Cognome: {cognome}";
        }
    }
}
