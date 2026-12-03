using System.Runtime.CompilerServices;

namespace esGiocoOcaConsole
{
    internal class CTabellone
    {
        private Random random = new Random();
        private List<CCasella> caselle = new List<CCasella>();
        //private List<CGiocatore> giocatori = new List<CGiocatore>();

        private int g1 = 1;
        private int g2 = 1;
        private bool turno = false;
        private int lastRoll = 0;
        private int turniSaltatiG1 = 0;
        private int turniSaltatiG2 = 0;
        private bool prigioneG1 = false;
        private bool prigioneG2 = false;
        private int vecchiaPosG1;
        private int vecchiaPosG2;

        private event EventHandler? Vittoria;
        public bool vittoria { get; set; } = false;
        public event EventHandler<string>? Message;

        public CTabellone()
        {
            Vittoria += GestisciVittoria;

            for (int i = 1; i <= 63; i++)
            {
                switch (i)
                {
                    case 5:
                    case 9:
                    case 18:
                    case 27:
                    case 36:
                    case 45:
                    case 54:
                        caselle.Add(new CCasella(i, Azioni.Oca));
                        break;

                    case 6:
                        caselle.Add(new CCasella(i, Azioni.Ponte));
                        break;

                    case 19:
                        caselle.Add(new CCasella(i, Azioni.Casa));
                        break;

                    case 31:
                        caselle.Add(new CCasella(i, Azioni.Prigione));
                        break;

                    case 42:
                        caselle.Add(new CCasella(i, Azioni.Labirinto));
                        break;

                    case 58:
                        caselle.Add(new CCasella(i, Azioni.Scheletro));
                        break;

                    default:
                        caselle.Add(new CCasella(i, Azioni.Nessuna));
                        break;
                }
            }

            foreach (CCasella c in caselle)
            {
                c.Oca += GestisciOca;
                c.Ponte += GestisciPonte;
                c.Labirinto += GestisciLabirinto;
                c.Scheletro += GestisciScheletro;
                c.Casa += GestisciCasa;
                c.Prigione += GestisciPrigione;
            }
        }

        public void LanciaDadi()
        {
            if (vittoria) return;

            int dado1 = random.Next(1, 7);
            int dado2 = random.Next(1, 7);
            int somma = dado1 + dado2;
            lastRoll = somma;
            vecchiaPosG1 = g1;
            vecchiaPosG2 = g2;

            if (!turno && prigioneG1)
            {
                OnMessage("Giocatore 1 è in prigione");
                turno = !turno;
                return;
            }
            else if (turno && prigioneG2)
            {
                OnMessage("Giocatore 2 è in prigione");
                turno = !turno;
                return;
            }
            
            if (!turno)
            {
                if (turniSaltatiG1 > 0)
                {
                    turniSaltatiG1--;

                    OnMessage($"Giocatore 1 fermo alla Casa. Turni rimanenti: {turniSaltatiG1}");

                    turno = !turno;
                    return;
                }

                g1 += somma;
            }
            else
            {
                if (turniSaltatiG2 > 0)
                {
                    turniSaltatiG2--;

                    OnMessage($"Giocatore 2 fermo alla Casa. Turni rimanenti: {turniSaltatiG2}");

                    turno = !turno;
                    return;
                }

                g2 += somma;
            }

            OnMessage($"Dado 1: {dado1}, Dado 2: {dado2}, Somma: {somma}");
            GestioneGioco(somma);
        }

        public void GestioneGioco(int movimento)
        {
            if (!turno)
            {
                OnMessage($"Giocatore 1 ha lanciato i dadi, risultato: {movimento}. Nuova posizione: {g1}");
                if (g1 == 63)
                {
                    OnVittoria();
                    return;
                }
                else if (g1 > 63)
                {
                    g1 = 63 - (g1 - 63);
                    OnMessage($"Giocatore 1 ha superato la casella 63, torna indietro a: {g1}");
                }
                else
                {
                    OnMessage($"Giocatore 1 si trova sulla casella: {g1}");
                }
            }
            else
            {
                OnMessage($"Giocatore 2 ha lanciato i dadi, risultato: {movimento}. Nuova posizione: {g2}");
                if (g2 == 63)
                {
                    OnVittoria();
                    return;
                }
                else if (g2 > 63)
                {
                    g2 = 63 - (g2 - 63);
                    OnMessage($"Giocatore 2 ha superato la casella 63, torna indietro a: {g2}");
                }
                else
                {
                    OnMessage($"Giocatore 2 si trova sulla casella: {g2}");
                }
            }

            if (g1 == 31 && prigioneG2)
            {
                prigioneG2 = false;
                OnMessage("Giocatore 2 liberato dalla prigione");
            }

            if (g2 == 31 && prigioneG1)
            {
                prigioneG1 = false;
                OnMessage("Giocatore 1 liberato dalla prigione");
            }

            if (g1 == g2)
            {
                if (!turno)
                {
                    g2 = vecchiaPosG1;
                    OnMessage("Giocatore 2 rimandato alla posizione precedente di G1");
                }
                else
                {
                    g1 = vecchiaPosG2;
                    OnMessage("Giocatore 1 rimandato alla posizione precedente di G2");
                }
            }

            ControllaPosizioneCorrente();

            turno = !turno;
        }

        private void ControllaPosizioneCorrente()
        {
            if (!turno)
            {
                caselle[g1 - 1].LanciaAzione();
            }
            else
            {
                caselle[g2 - 1].LanciaAzione();
            }
        }

        public void OnVittoria()
        {
            Vittoria?.Invoke(this, EventArgs.Empty);
        }

        public void GestisciOca(object? sender, EventArgs e)
        {
            OnMessage("Casella dell'oca: avanza dello stesso numero di caselle");

            if (!turno)
            {
                g1 += lastRoll;
                if (g1 == 63)
                {
                    OnVittoria();
                    return;
                }
                else if (g1 > 63)
                {
                    g1 = 63 - (g1 - 63);
                    OnMessage($"Giocatore 1 ha superato la casella 63, torna indietro a: {g1}");
                }
            }
            else
            {
                g2 += lastRoll;
                if (g2 == 63)
                {
                    OnVittoria();
                    return;
                }
                else if (g2 > 63)
                {
                    g2 = 63 - (g2 - 63);
                    OnMessage($"Giocatore 2 ha superato la casella 63, torna indietro a: {g2}");
                }
            }

            OnMessage($"Giocatore {(turno ? "2" : "1")} si trova sulla casella: {(turno ? g2 : g1)}");
            ControllaPosizioneCorrente();
        }

        public void GestisciPonte(object? sender, EventArgs e)
        {
            OnMessage("Casella del ponte");

            if (!turno)
            {
                g1 += lastRoll;
            }
            else
            {
                g2 += lastRoll;
            }

            ControllaPosizioneCorrente();
        }

        public void GestisciCasa(object? sender, EventArgs e)
        {
            OnMessage("Casella della casa: salta 3 turni");

            if (!turno)
            {
                turniSaltatiG1 = 3;
            }
            else
            {
                turniSaltatiG2 = 3;
            }
        }

        public void GestisciPrigione(object? sender, EventArgs e)
        {
            OnMessage("Casella della prigione");

            if (!turno)
                prigioneG1 = true;
            else
                prigioneG2 = true;
        }

        public void GestisciLabirinto(object? sender, EventArgs e)
        {
            OnMessage("Casella del labirinto: torna alla casella 39");
            if (!turno)
            {
                g1 = 39;
            }
            else
            {
                g2 = 39;
            }
        }

        public void GestisciScheletro(object? sender, EventArgs e)
        {
            OnMessage("Casella dello scheletro: torna alla casella 1");
            if (!turno)
            {
                g1 = 1;
            }
            else
            {
                g2 = 1;
            }
        }

        public void OnMessage(string message)
        {
            Message?.Invoke(this, message);
        }

        public void GestisciVittoria(object? sender, EventArgs e)
        {
            if (!turno)
            {
                OnMessage("Giocatore 1 ha vinto!");
            }
            else
            {
                OnMessage("Giocatore 2 ha vinto!");
            }

            vittoria = true;

            return;
        }   
    }
}
