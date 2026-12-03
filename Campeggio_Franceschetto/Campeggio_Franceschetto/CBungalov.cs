using System;

namespace Campeggio_Franceschetto
{
    internal class CBungalov : CSistemazione
    {
        private static int tariffa = 70;
        private int NumeroCamere;

        public CBungalov(int code, string zone, int nc) : base(code, zone)
        {
            NumeroCamere = nc;
        }

        public override double CalcolaTariffa(int notti)
        {
            double unitario = 2.5 * notti * PersoneOspitate;
            double tot = unitario + tariffa;
            return tot;
        }

        public override string Descrizione()
        {
            string form = $"Bungalov - Codice: {Codice} - Zona: {Zona} - Occupato: {(Occupata == true ? $"Sì - Nome ospite: {NomeOspite} - Data arrivo: {DataArrivo.ToString()} - Persone ospitate: {PersoneOspitate}" : "No")} - Numero camere: {NumeroCamere}";
            return form;
        }
    }
}
