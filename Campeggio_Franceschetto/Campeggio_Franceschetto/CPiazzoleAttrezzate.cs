using System;
using System.Collections.Generic;
using System.Text;

namespace Campeggio_Franceschetto
{
    internal class CPiazzoleAttrezzate : CPiazzole
    {
        public CPiazzoleAttrezzate(int code, string zone, double surface) : base (code, zone, surface)
        {
        }

        public override double CalcolaTariffa(int notti)
        {
            return base.CalcolaTariffa(notti) + 5;
        }

        public override string Descrizione()
        {
            string form = $"Piazzola attrezzata - Codice: {Codice} - Zona: {Zona} - Occupato: {(Occupata == true ? $"Sì - Nome ospite: {NomeOspite} - Data arrivo: {DataArrivo.ToString()} - Persone ospitate: {PersoneOspitate}" : "No")} - Superficie: {Superfice} m² - Piazzola monita di elettricità";
            return form;
        }
    }
}
