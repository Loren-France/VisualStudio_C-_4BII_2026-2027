using System;
using System.Collections.Generic;
using System.Text;

namespace Campeggio_Franceschetto
{
    internal abstract class CSistemazione
    {
        public int Codice { get; set; }
        public string Zona { get; set; }
        public bool Occupata { get; set; }
        public string NomeOspite { get; set; }
        public DateTime? DataArrivo { get; set; }
        public int PersoneOspitate { get; set; }

        public CSistemazione(int code, string zone)
        {
            Codice = code;
            Zona = zone;
            Occupata = false;
        }

        public abstract double CalcolaTariffa(int notti);
        public abstract string Descrizione();
    }
}
