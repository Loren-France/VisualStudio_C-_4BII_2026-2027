using Avalonia.Controls;
using Avalonia.Data;
using Microsoft.Win32.SafeHandles;

namespace Campeggio_Franceschetto;

public partial class MainWindow : Window
{
    static CGestionale gestione = new CGestionale();
    public MainWindow()
    {
        InitializeComponent();
    }

    private void btnAggiungiSistemazione_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        int codice;
        string zona = txtZona.Text;

        if (int.TryParse(txtCode.Text, out codice))
        {
            txtMessage.Text = "Errore, codice immesso non valido";
        }

        if (string.IsNullOrWhiteSpace(zona))
        {
            txtMessage.Text = "Errore, zona immessa non valida";
            
        }

        if (cmbTipo.SelectedIndex == 0)
        {
            double superfice = 0;

            if (double.TryParse(txtSuperfice.Text, out superfice))
            {
                txtMessage.Text = "Errore, valore di superfice non valido";
                
            }

            CPiazzole nuovaPiazzola = new CPiazzole(codice, zona, superfice);
            gestione.AggiungiSistemazione(nuovaPiazzola);
            Aggiorna();
        }
        else if (cmbTipo.SelectedIndex == 1)
        {
            double superfice = 0;

            if (double.TryParse(txtSuperfice.Text, out superfice))
            {
                txtMessage.Text = "Errore, valore di superfice non valido";
                
            }

            CPiazzoleAttrezzate nuovoBungalov = new CPiazzoleAttrezzate(codice, zona, superfice);
            gestione.AggiungiSistemazione(nuovoBungalov);
            Aggiorna();
        }
        else
        {
            int numerocamere = (int)nudCamere.Value;

            CBungalov nuovaPiazzola = new CBungalov(codice, zona, numerocamere);
            gestione.AggiungiSistemazione(nuovaPiazzola);
            Aggiorna();
        }
        txtMessage.Text = "(Messaggi di errore qui)";
    }

    private void cmbTipo_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (cmbTipo.SelectedIndex < 0 || cmbTipo.SelectedItem == null)
        {
            txtMessage.Text = "Errore seleziona tipo di sistemazione da aggiungere";
            
        }
        else if (cmbTipo.SelectedIndex == 0 || cmbTipo.SelectedIndex == 1)
        {
            pnlPiazzole.IsVisible = true;
            pnlBungalov.IsVisible = false;
        }
        else
        {

            pnlPiazzole.IsVisible = false;
            pnlBungalov.IsVisible = true;
        }
    }

    private void Aggiorna()
    {
        lstSistemazioni.Items.Clear();

        foreach(var s in gestione.ListaSistemazioni)
        {
            lstSistemazioni.Items.Add(s.Descrizione());
        }
    }
}