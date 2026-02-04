using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace HelloAndroid2026;

public partial class MainPage : ContentPage
{
    int count = 0;
    static readonly HttpClient httpClient = new()
    {
        DefaultRequestHeaders =
        {
            { "User-Agent", "HelloAndroid2026/1.0 (contact: your-email@example.com)" } // Remplacez par un contact réel si production
        }
    };

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCounterClicked(object? sender, EventArgs e)
    {
        if (!double.TryParse(LatEntry?.Text?.Trim(), out var lat) ||
            !double.TryParse(LonEntry?.Text?.Trim(), out var lon))
        {
            await DisplayAlert("Erreur", "Veuillez saisir des coordonnées valides (latitude et longitude).", "OK");
            return;
        }

        SetBusy(true);
        try
        {
            var url = $"https://nominatim.openstreetmap.org/reverse?lat={lat.ToString(System.Globalization.CultureInfo.InvariantCulture)}&lon={lon.ToString(System.Globalization.CultureInfo.InvariantCulture)}&format=jsonv2&addressdetails=1";
            using var resp = await httpClient.GetAsync(url);
            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.TryGetProperty("error", out var err))
            {
                ResultLabel.Text = $"Aucun emplacement trouvé: {err.GetString()}";
                return;
            }

            var display = root.GetProperty("display_name").GetString();
            ResultLabel.Text = $"Adresse trouvée : {display}";
            AddressEntry.Text = display;
        }
        catch (Exception ex)
        {
            ResultLabel.Text = $"Erreur: {ex.Message}";
        }
        finally
        {
            SetBusy(false);
        }
    }

    void SetBusy(bool busy)
    {
        BusyIndicator.IsRunning = busy;
        BusyIndicator.IsVisible = busy;
        GeocodeAddressBtn.IsEnabled = !busy;
        ReverseGeocodeBtn.IsEnabled = !busy;
        CounterBtn.IsEnabled = !busy;
    }
}