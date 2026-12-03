using System;
using System.Collections.Generic;
using System.Text;

namespace Campeggio_Franceschetto
{
    internal class CGestionale
    {
        public List<CSistemazione> ListaSistemazioni = new List<CSistemazione>();

        public CGestionale()
        {
        }

        public void AggiungiSistemazione(CSistemazione aggiungere)
        {
            ListaSistemazioni.Add(aggiungere);
        }

        public void RegistraArrivo(CSistemazione arrivo)
        {
            arrivo.Occupata = true;
            arrivo.DataArrivo = DateTime.Now;
        }

        public void RegistraPartenza(CSistemazione partenza)
        {
            partenza.Occupata = false;
            partenza.DataArrivo = null;
            partenza.NomeOspite = "";
            partenza.PersoneOspitate = 0;
        }
    }
}
