namespace BibliotecaNEW;

public class Libro : Materiale
{
    public string Autore { get; set; }

    public Libro(string codice, string titolo, int anno, string autore)
        : base(codice, titolo, anno)
    {
        Autore = autore;
    }

    public override int GiorniPrestito()
    {
        return 30;
    }

    public override double Penale(int giorniRitardo)
    {
        return giorniRitardo * 0.20;
    }

    public override string Descrizione()
    {
        return base.Descrizione() + " - autore: " + Autore;
    }
}
