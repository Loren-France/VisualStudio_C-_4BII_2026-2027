using System.Security.Cryptography.X509Certificates;

namespace esGiocoOcaConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CTabellone tabellone = new CTabellone();

            tabellone.Message += GestioneOutput;

            while (!tabellone.vittoria)
            {
                Console.WriteLine("\nPremi un tasto per lanciare i dadi...");
                Console.ReadKey();
                tabellone.LanciaDadi();
            }

            Console.WriteLine("Gioco terminato.");
            return;
        }

        static void GestioneOutput(object? sender, string message)
        {
            Console.WriteLine(message);
        }
    }
}
