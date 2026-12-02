using System;

namespace BibliotecaNEW;

// Classe base: i dati comuni a libri, audiolibri e riviste.
public abstract class Materiale
{
    public string Codice { get; set; }
    public string Titolo { get; set; }
    public int Anno { get; set; }

    // Dati del prestito
    public bool InPrestito { get; set; }
    public string Utente { get; set; }
    public DateTime DataPrestito { get; set; }

    public Materiale(string codice, string titolo, int anno)
    {
        Codice = codice;
        Titolo = titolo;
        Anno = anno;
        InPrestito = false;
        Utente = "";
    }

    // Ogni tipo decide quanti giorni si tiene e quanto costa il ritardo.
    public abstract int GiorniPrestito();
    public abstract double Penale(int giorniRitardo);

    // Giorni di ritardo rispetto alla scadenza (0 se riconsegnato in tempo).
    public int GiorniRitardo(DateTime riconsegna)
    {
        DateTime scadenza = DataPrestito.AddDays(GiorniPrestito());
        int giorni = (riconsegna - scadenza).Days;
        if (giorni < 0)
            giorni = 0;
        return giorni;
    }

    // Parte comune della descrizione: le sottoclassi aggiungono il loro dato.
    public virtual string Descrizione()
    {
        return Codice + " - " + Titolo + " (" + Anno + ")";
    }

    // Stato del prestito, mostrato nell'elenco.
    public string Stato()
    {
        if (InPrestito)
            return "in prestito a " + Utente ;
        return "disponibile";
    }
}
