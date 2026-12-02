namespace BibliotecaNEW;

public class Rivista : Materiale
{
    public int Numero { get; set; }

    public Rivista(string codice, string titolo, int anno, int numero)
        : base(codice, titolo, anno)
    {
        Numero = numero;
    }

    public override int GiorniPrestito()
    {
        return 7;
    }

    public override double Penale(int giorniRitardo)
    {
        double penale = giorniRitardo * 0.10;
        if (penale > 2)
            penale = 2;                            // massimo 2 euro
        return penale;
    }

    public override string Descrizione()
    {
        return base.Descrizione() + " - numero: " + Numero;
    }
}
