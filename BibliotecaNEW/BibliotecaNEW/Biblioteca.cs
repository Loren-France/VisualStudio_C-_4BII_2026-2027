using System;
using System.Collections.Generic;

namespace BibliotecaNEW;

// Gestisce tutti i materiali. Non sa niente della finestra:
// se qualcosa non va, lancia un'eccezione con il messaggio da mostrare.
public class Biblioteca
{
    public List<Materiale> Materiali { get; set; }

    public Biblioteca()
    {
        Materiali = new List<Materiale>();

        // Materiali di esempio, uno per tipo
        Materiali.Add(new Libro("L1", "I promessi sposi", 1840, "Alessandro Manzoni"));
        Materiali.Add(new Audiolibro("A1", "Pinocchio", 1883, "Carlo Collodi", 180));
        Materiali.Add(new Rivista("R1", "Focus", 2026, 400));
    }

    public void Aggiungi(Materiale nuovo)
    {
        foreach (Materiale m in Materiali)
        {
            if (m.Codice == nuovo.Codice)
                throw new Exception("Esiste già un materiale con il codice " + nuovo.Codice);
        }
        Materiali.Add(nuovo);
    }

    public void Presta(Materiale m, string utente)
    {
        if (m.InPrestito)
            throw new Exception("Il materiale è già in prestito");
        if (string.IsNullOrWhiteSpace(utente))
            throw new Exception("Inserire il nome dell'utente");

        m.InPrestito = true;
        m.Utente = utente;
        m.DataPrestito = DateTime.Today;
    }

    // Registra la restituzione e restituisce la penale da pagare.
    public double Restituisci(Materiale m, DateTime riconsegna)
    {
        if (!m.InPrestito)
            throw new Exception("Il materiale non è in prestito");
        if (riconsegna < m.DataPrestito)
            throw new Exception("La data di riconsegna è precedente al prestito");

        double penale = m.Penale(m.GiorniRitardo(riconsegna));
        m.InPrestito = false;
        m.Utente = "";
        return penale;
    }

    public int NumeroDisponibili()
    {
        int n = 0;
        foreach (Materiale m in Materiali)
        {
            if (!m.InPrestito)
                n++;
        }
        return n;
    }

    public int NumeroInPrestito()
    {
        return Materiali.Count - NumeroDisponibili();
    }
}
