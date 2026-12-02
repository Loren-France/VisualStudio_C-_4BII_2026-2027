using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using BibliotecaNEW;

namespace BibliotecaNEW;

public partial class MainWindow : Window
{
    Biblioteca biblioteca = new Biblioteca();

    public MainWindow()
    {
        InitializeComponent();
        cmbTipo.SelectedIndex = 0;                      // all'avvio è scelto "Libro"
        dtpRiconsegna.SelectedDate = DateTime.Today;    // data di riconsegna proposta: oggi
        Aggiorna();
    }

    // Ricostruisce l'elenco e il riepilogo a partire dalla biblioteca.
    private void Aggiorna()
    {
        lstMateriali.Items.Clear();
        foreach (Materiale m in biblioteca.Materiali)
        {
            lstMateriali.Items.Add(m.Descrizione() + " - " + m.Stato());
        }

        txtRiepilogo.Text = "Materiali: " + biblioteca.Materiali.Count
            + "     Disponibili: " + biblioteca.NumeroDisponibili()
            + "     In prestito: " + biblioteca.NumeroInPrestito();
    }

    // L'elenco ha gli elementi nello stesso ordine della lista della biblioteca.
    private Materiale MaterialeSelezionato()
    {
        if (lstMateriali.SelectedIndex < 0)
            throw new Exception("Selezionare un materiale dall'elenco");
        return biblioteca.Materiali[lstMateriali.SelectedIndex];
    }

    private void CmbTipo_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (cmbTipo.SelectedIndex == 2)
            lblSpecifico.Text = "Numero uscita";
        else
            lblSpecifico.Text = "Autore";

        if (cmbTipo.SelectedIndex == 1)
            pnlDurata.IsVisible = true;
        else
            pnlDurata.IsVisible = false;
    }

    private void BtnAggiungi_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            string codice = txtCodice.Text ?? "";       // se la casella è vuota, Text può valere null
            string titolo = txtTitolo.Text ?? "";
            string specifico = txtSpecifico.Text ?? "";

            if (codice.Trim() == "" || titolo.Trim() == "")
                throw new Exception("Inserire codice e titolo");

            int anno;
            if (!int.TryParse(txtAnno.Text, out anno) || anno < 1450 || anno > DateTime.Today.Year)
                throw new Exception("Anno non valido");

            Materiale nuovo;

            if (cmbTipo.SelectedIndex == 0)              // Libro
            {
                if (specifico.Trim() == "")
                    throw new Exception("Inserire l'autore");
                nuovo = new Libro(codice, titolo, anno, specifico);
            }
            else if (cmbTipo.SelectedIndex == 1)         // Audiolibro
            {
                if (specifico.Trim() == "")
                    throw new Exception("Inserire l'autore");
                int durata;
                if (!int.TryParse(txtDurata.Text, out durata) || durata <= 0)
                    throw new Exception("Durata non valida");
                nuovo = new Audiolibro(codice, titolo, anno, specifico, durata);
            }
            else                                          // Rivista
            {
                int numero;
                if (!int.TryParse(specifico, out numero) || numero <= 0)
                    throw new Exception("Numero dell'uscita non valido");
                nuovo = new Rivista(codice, titolo, anno, numero);
            }

            biblioteca.Aggiungi(nuovo);
            Aggiorna();
            txtMessaggio.Text = "Materiale aggiunto";
        }
        catch (Exception ex)
        {
            txtMessaggio.Text = ex.Message;
        }
    }

    private void BtnPresta_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            Materiale m = MaterialeSelezionato();
            biblioteca.Presta(m, txtUtente.Text ?? "");
            Aggiorna();
            txtMessaggio.Text = "Prestito registrato";
        }
        catch (Exception ex)
        {
            txtMessaggio.Text = ex.Message;
        }
    }

    private void BtnRestituisci_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            Materiale m = MaterialeSelezionato();
            if (dtpRiconsegna.SelectedDate == null)
                throw new Exception("Scegliere la data di riconsegna");

            DateTime riconsegna = dtpRiconsegna.SelectedDate.Value.Date;
            double penale = biblioteca.Restituisci(m, riconsegna);
            int ritardo = m.GiorniRitardo(riconsegna);   // la data del prestito resta salvata

            Aggiorna();
            txtMessaggio.Text = "Restituito. Ritardo: " + ritardo + " giorni - Penale: "
                + penale.ToString("0.00") + " €";
        }
        catch (Exception ex)
        {
            txtMessaggio.Text = ex.Message;
        }
    }
}
