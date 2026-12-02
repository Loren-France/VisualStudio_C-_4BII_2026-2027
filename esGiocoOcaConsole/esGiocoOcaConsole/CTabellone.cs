namespace esGiocoOcaConsole
{
    internal class CTabellone
    {
        List<CCasella> caselle = new List<CCasella>();
        List<CGiocatore> giocatori = new List<CGiocatore>();

        int g1 = 0;
        int g2 = 0;
        bool turno = false;

        public CTabellone()
        {
            /*for (int i = 0; i < 63; i++)
            {
                if (i == 5 || i == 9 || i == 18 || i == 27 || i == 36 || i == 45 || i == 54)
                {
                    caselle.Add(new CCasella(i, Azioni.Oca));
                }
                else if (i == 6)
                {
                    caselle.Add(new CCasella(i, Azioni.Ponte));
                }
                else if (i == 19)
                {
                    caselle.Add(new CCasella(i, Azioni.Casa));
                }
                else if (i == 31)
                {
                    caselle.Add(new CCasella(i, Azioni.Prigione));
                }
                else if (i == 42)
                {
                    caselle.Add(new CCasella(i, Azioni.Labirinto));
                }
                else if (i == 58)
                {
                    caselle.Add(new CCasella(i, Azioni.Scheletro));
                }
                else
                {
                    caselle.Add(new CCasella(i, Azioni.Nessuna));
                }
            }*/

            for (int i = 0; i < 63; i++)
            {
                switch (i)
                {
                    case 5:
                        break;


                }
            }
        }
    }
}
