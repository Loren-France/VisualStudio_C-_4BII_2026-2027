using System;
using System.IO;

namespace esAvaloniaReGuardiePedoni
{
    internal class CGuardia : CPedina, ICatturabile
    {
        public CGuardia(string nome) : base(nome)
        {
            this.Nome = nome;
        }

        public override void Azione(object? sender, EventArgs e)
        {
            string FileName = "output.txt";
            string message = $"La Guardia {this.Nome} sta difendendo.\n";

            File.AppendAllText(FileName, message);

            base.Comunica(message);
        }

        public void Cattura()
        {
            string FileName = "output.txt";
            string message = $"La Guardia {this.Nome} è stata catturata.\n";
            File.AppendAllText(FileName, message);
        }
    }
}
