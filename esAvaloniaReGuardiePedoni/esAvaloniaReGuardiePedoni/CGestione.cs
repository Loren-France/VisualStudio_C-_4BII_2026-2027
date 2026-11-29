using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;

namespace esAvaloniaReGuardiePedoni
{
    internal class CGestione
    {
        const int MaxCommand = 100;
        public string[] comandi;
        public ObservableCollection<string> ViewCommand = new ObservableCollection<string>();
        public ObservableCollection<string> Registro = new ObservableCollection<string>();
        private List<string> catturati = new List<string>();
        private int ComandNumber = 0;
        public string AfterCommand { get { return comandi[indice + 1]; } }
        public string NomeRe = string.Empty;
        public ObservableCollection<string> NomiGuardie;
        public ObservableCollection<string> NomiPedoni;
        string FileName = "input.txt";
        private int indice = 2;
        public bool terminato = false;

        //Necessità dell'evento cattura e attacca

        public event EventHandler<string>? Cattura;

        public event EventHandler? AttaccaRe;

        public CGestione()
        {
        }

        public void OnCattura(string nome)
        {
            Cattura?.Invoke(this, nome);
        }

        public void OnAttacca()
        {
            AttaccaRe?.Invoke(this, EventArgs.Empty);
        }

        public void Inizializza(string filePath)
        {
            this.FileName = filePath;
            indice = 2;
            ComandNumber = 0;
            terminato = false;

            catturati.Clear();
            Registro.Clear();

            if (!File.Exists(FileName))
            {
                throw new FileNotFoundException($"Il file {FileName} non esiste.");
            }

            File.WriteAllText("output.txt", "");

            comandi = File.ReadAllLines(FileName);

            if (comandi.Length < 3)
                throw new InvalidDataException("Il file deve contenere almeno le tre righe con i nomi.");

            ViewCommand = new ObservableCollection<string>(comandi);

            for (int i = 3; i < comandi.Length; i++)
            {
                ViewCommand.Add(comandi[i]);
            }

            NomeRe = comandi[0].Trim();

            NomiGuardie = new ObservableCollection<string>(comandi[1].Split(' ', StringSplitOptions.RemoveEmptyEntries));

            NomiPedoni = new ObservableCollection<string>(comandi[2].Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }

        //public void EseguiComando(string comando)
        //{

        //    if (indice >= comandi.Length || indice > MaxCommand)
        //    {
        //        terminato = true;
        //        return;
        //    }

        //    Registro.Add($"> {comando}");

        //    string[] parti = comando.Trim().Split(' ');

        //    if (parti[0] == "Attacca" && parti.Length == 2 && parti[1] == "Re")
        //    {
        //        AttaccaRe?.Invoke(this, EventArgs.Empty);
        //        Registro.Add(re.Azione());

        //        foreach (CGuardia g in guardie)
        //        {
        //            Registro.Add(g.Azione());
        //        }

        //        foreach (CPedone p in pedoni)
        //        {
        //            Registro.Add(p.Azione());
        //        }
        //    }
        //    else if (parti[0] == "Cattura" && parti.Length == 2)
        //    {
        //        string nome = parti[1];

        //        for (int i = 0; i < NomiGuardie.Length; i++)
        //        {
        //            if (NomiGuardie[i] == nome)
        //            {
        //                CGuardia guardia = guardie[i];
        //                Cattura?.Invoke(this, nome);
        //                NomiGuardie[i] = null;
        //                return;
        //            }
        //        }

        //        for (int i = 0; i < NomiPedoni.Length; i++)
        //        {
        //            if (NomiPedoni[i] == nome)
        //            {
        //                Cattura?.Invoke(this, nome);
        //                NomiPedoni[i] = null;
        //                return;
        //            }
        //        }
        //    }
        //    else if (comando.Trim() == "End")
        //    {
        //        Registro.Add("Simulazione terminata");

        //        terminato = true;
        //    }
        //    else
        //    {
        //        Registro.Add($"Comando non valido: {comando}");
        //    }
        //}

        public bool EseguiPasso()
        {
            if (terminato)
                return false;
            else if (ComandNumber == MaxCommand)
                return false;

            indice++;
            ComandNumber++;

            string comando = comandi[indice].Trim();

            Registro.Add($"> {comando}");

            if (comando == "Attacca Re")
            {
                OnAttacca();
                return true;
            }
            else if (comando.StartsWith("Cattura "))
            {
                string nome = comando.Substring("Cattura ".Length).Trim();

                if (nome == NomeRe)
                    return true;

                if (catturati.Contains(nome))
                    return true;

                if (NomiGuardie.Contains(nome))
                {
                    Registro.Add($"La Guardia {nome} è stata catturata");
                }
                else
                {
                    Registro.Add($"Il Pedone {nome} è stato catturato");
                }

                catturati.Add(nome);

                OnCattura(nome);

                return true;
            }
            else if (comando == "End")
            {
                terminato = true;
                Registro.Add("Simulazione terminata");
                return true;
            }
            else
            {
                Registro.Add($"Comando non valido: {comando}");
                return false;
            }
        }
    }
}
