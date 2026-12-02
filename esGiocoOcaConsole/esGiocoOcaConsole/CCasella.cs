namespace esGiocoOcaConsole
{
    public enum Azioni
    {
        Nessuna,
        Oca,
        Ponte,
        Casa,
        Prigione,
        Labirinto,
        Scheletro
    }
    internal class CCasella
    {
        private int numeroCasella { get; set; }
        private Azioni Tipoazione;
        public event EventHandler? Oca;
        public event EventHandler? Ponte;
        public event EventHandler? Casa;
        public event EventHandler? Prigione;
        public event EventHandler? Labirinto;
        public event EventHandler? Scheletro;
        public CCasella(int numero, Azioni tipo)
        {
            numeroCasella = numero;
            Tipoazione = tipo;
        }

        public void LanciaAzione(CCasella DaLanciare)
        {
            switch (DaLanciare.Tipoazione)
            {
                case Azioni.Nessuna:
                    break;

                case Azioni.Oca:
                    Oca?.Invoke(this, EventArgs.Empty);
                    break;

                case Azioni.Ponte:
                    Ponte?.Invoke(this, EventArgs.Empty);
                    break;

                case Azioni.Casa:
                    Casa?.Invoke(this, EventArgs.Empty);
                    break;

                case Azioni.Prigione:
                    Prigione?.Invoke(this, EventArgs.Empty);
                    break;

                case Azioni.Labirinto:
                    Labirinto?.Invoke(this, EventArgs.Empty);
                    break;

                case Azioni.Scheletro:
                    Scheletro?.Invoke(this, EventArgs.Empty);
                    break;

                default:
                    break;
            }
        }


    }
}
