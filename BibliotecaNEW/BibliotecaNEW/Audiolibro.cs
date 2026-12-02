namespace BibliotecaNEW;

// Un audiolibro è un libro con in più la durata.
public class Audiolibro : Libro
{
    public int Durata { get; set; }

    public Audiolibro(string codice, string titolo, int anno, string autore, int durata)
        : base(codice, titolo, anno, autore)
    {
        Durata = durata;
    }

    public override int GiorniPrestito()
    {
        return 14;
    }

    public override double Penale(int giorniRitardo)
    {
        return base.Penale(giorniRitardo) * 2;     // il doppio della penale di un libro
    }

    public override string Descrizione()
    {
        return base.Descrizione() + " - durata: " + Durata + " min";
    }
}
