using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Microsoft.Win32;

namespace esAvaloniaReGuardiePedoni;

public partial class MainWindow : Window
{
    static CGestione gestionale = new CGestione();

    public delegate void DelegatoCattura(object s, RoutedEventArgs e);

    public MainWindow()
    {
        InitializeComponent();

        gestionale.AttaccaRe += GestioneAttaccoRe;
        gestionale.Cattura += GestioneCatturaPedina;
    }

    private void btnPasso_Click(object? sender, RoutedEventArgs e)
    {
        if (gestionale.EseguiPasso())
        {
            lstInput.SelectedIndex++;
        }
    }

    private async void btnEseguiTutto_Click(object? sender, RoutedEventArgs e)
    {
        while (!gestionale.terminato)
        {
            if (gestionale.EseguiPasso())
            {
                lstInput.SelectedIndex++;
            }

            await Task.Delay(1000);
        }
    }

    private void PopolaPanel()
    {
        List<CPedina> pedine = new List<CPedina>();

        pedine.Add(new CRe(gestionale.NomeRe));

        for (int i = 0; i < gestionale.NomiGuardie.Count; i++)
        {
            pedine.Add(new CGuardia(gestionale.NomiGuardie[i]));
        }

        for (int i = 0; i < gestionale.NomiPedoni.Count; i++)
        {
            pedine.Add(new CPedone(gestionale.NomiPedoni[i]));
        }

        wpScacchiera.Children.Clear();
        foreach (var pedina in pedine)
        {
            Button button;

            gestionale.AttaccaRe += pedina.Azione;
            gestionale.Cattura += pedina.OnCatturaPedina;
            pedina.Messaggio += MessaggioPedina;

            if (pedina is CRe)
            {
                button = new Button
                {
                    Content = $"👑 \n {pedina.Nome}",
                    Tag = pedina.Nome,
                    Width = 100,
                    Height = 50,
                    Margin = new Avalonia.Thickness(5),
                };
                wpScacchiera.Children.Add(button);
            }
            else if (pedina is CGuardia)
            {
                button = new Button
                {
                    Content = $"🛡️ \n {pedina.Nome}",
                    Tag = pedina.Nome,
                    Width = 100,
                    Height = 50,
                    Margin = new Avalonia.Thickness(5)
                };

                button.Click += CliccataPedina;
                wpScacchiera.Children.Add(button);
            }
            else if (pedina is CPedone)
            {
                button = new Button
                {
                    Content = $"♟ \n {pedina.Nome}",
                    Tag = pedina.Nome,
                    Width = 100,
                    Height = 50,
                    Margin = new Avalonia.Thickness(5)
                };
                button.Click += CliccataPedina;
                wpScacchiera.Children.Add(button);
            }
        }
    }

    private async void GestioneAttaccoRe(object? sender, EventArgs e)
    {
        foreach (var child in wpScacchiera.Children)
        {
            if (child is Button btn)
            {
                string testo = btn.Content.ToString()!;

                if (testo == null) continue;

                if (testo.Contains("👑"))
                {
                    btn.Background = Avalonia.Media.Brushes.Red;

                }
                else if (testo.Contains("🛡"))
                {
                    btn.Background = Avalonia.Media.Brushes.LightBlue;
                }
                else if (testo.Contains('♟'))
                {
                    btn.Background = Avalonia.Media.Brushes.Yellow;
                }
            }
        }

        await Task.Delay(1000);

        foreach (var child in wpScacchiera.Children)
        {
            if (child is Button btn)
            {
                btn.ClearValue(Button.BackgroundProperty);
            }
        }
    }

    private void CliccataPedina(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn)
        {
            string nome = btn.Tag.ToString();

            gestionale.Registro.Add($"> Cattura {nome}");

            if (gestionale.NomiGuardie.Contains(nome))
            {
                gestionale.Registro.Add($"La Guardia {nome} è stata catturata");
            }
            else
            {
                gestionale.Registro.Add($"Il Pedone {nome} è stato catturato");
            }

            gestionale.OnCattura(nome);
        }
    }

    private void MessaggioPedina(object? sender, string msg)
    {
        gestionale.Registro.Add(msg);
    }

    private void GestioneCatturaPedina(object? sender, string nome)
    {
        foreach (var child in wpScacchiera.Children)
        {
            if (child is Button btn)
            {
                string rimuovere = btn.Tag.ToString();
                if (rimuovere == nome && nome != gestionale.NomeRe && (gestionale.NomiGuardie.Contains(nome) || gestionale.NomiPedoni.Contains(nome)))
                {
                    wpScacchiera.Children.Remove(btn);
                    break;
                }
            }
        }
    }

    private async void btnApriFile_Click(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(
        new FilePickerOpenOptions
        {
            AllowMultiple = false,
            Title = "Apri file",
            FileTypeFilter =
            [
                new FilePickerFileType("File di testo")
                {
                    Patterns = ["*.txt"]
                }
            ]
        });

        if (files.Count == 0)
            return;

        string? path = files[0].TryGetLocalPath();

        if (path == null)
            return;

        gestionale.Inizializza(path);

        lstInput.ItemsSource = gestionale.ViewCommand;
        lstOutput.ItemsSource = gestionale.Registro;

        lstInput.SelectedIndex = 0;

        PopolaPanel();
    }
}