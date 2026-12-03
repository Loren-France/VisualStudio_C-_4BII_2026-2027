using System;
using System.Collections.Generic;
using System.Text;

namespace Campeggio_Franceschetto
{
    internal class CPiazzole : CSistemazione
    {
        private static int tariffa = 18;
        public double Superfice;

        public CPiazzole(int code, string zone, double surface) : base(code, zone)
        {
            Superfice = surface;
        }

        public override double CalcolaTariffa(int notti)
        {
            double unitario = 2.5 * notti * PersoneOspitate;
            double tot = unitario + tariffa;
            return tot;
        }

        public override string Descrizione()
        {
            string form = $"Piazzola - Codice: {Codice} - Zona: {Zona} - Occupato: {(Occupata == true ? $"Sì  - Nome ospite: {NomeOspite} - Data arrivo: {DataArrivo.ToString()} - Persone ospitate: {PersoneOspitate}" : "No")} - Superficie: {Superfice} m²";
            return form;
        }
    }
}
