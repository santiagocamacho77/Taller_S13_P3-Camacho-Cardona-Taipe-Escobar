using System;
using System.Collections.ObjectModel;
using System.Linq;
using Taller_S13_P3.Models;
using Taller_S13_P3.Services;

namespace Taller_S13_P3.Views;

public partial class MenuPage : ContentPage
{
    private ObservableCollection<Medicina> _medicinas;
    private readonly DatabaseService _databaseService;

    public MenuPage()
    {
        InitializeComponent();
        _databaseService = new DatabaseService();
        _medicinas = new ObservableCollection<Medicina>();
        MedicinasCollectionView.ItemsSource = _medicinas;
        LoadMedicinas();
    }

    private async void LoadMedicinas()
    {
        var medicinas = await _databaseService.GetMedicinasAsync();
        _medicinas.Clear();
        foreach (var medicina in medicinas)
        {
            medicina.PropertyChanged += OnMedicinaPropertyChanged;
            _medicinas.Add(medicina);
        }
    }

    private void OnMedicinaPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Medicina.Subtotal))
            UpdateTotal();
    }

    private void OnIncrementClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Medicina medicina)
            medicina.Cantidad++;
    }

    private void OnDecrementClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Medicina medicina)
            if (medicina.Cantidad > 0)
                medicina.Cantidad--;
    }

    private void UpdateTotal()
    {
        var total = _medicinas.Sum(m => m.Subtotal);
        lblTotal.Text = $"Total Proyectado: ${total:F2}";
    }

    private async void OnGenerarFacturaClicked(object sender, EventArgs e)
    {
        var medicinasSeleccionadas = _medicinas.Where(m => m.Cantidad > 0).ToList();

        if (!medicinasSeleccionadas.Any())
        {
            await DisplayAlert("Error", "Seleccione al menos una medicina", "OK");
            return;
        }

        decimal subtotalOriginal = medicinasSeleccionadas.Sum(m => m.Subtotal);

        // Regra de negocio: Descuento del 5% si el subtotal supera $50.00
        decimal descuento = subtotalOriginal > 50.00m ? subtotalOriginal * 0.05m : 0.00m;
        decimal baseImponible = subtotalOriginal - descuento;
        decimal impuesto = baseImponible * 0.12m;
        decimal totalFinal = baseImponible + impuesto;

        var factura = new Factura
        {
            NumeroFactura = $"FAC-{DateTime.Now:yyyyMMddHHmmss}",
            Fecha = DateTime.Now,
            Subtotal = subtotalOriginal,
            Descuento = descuento,
            Impuesto = impuesto,
            Total = totalFinal
        };

        var facturaId = await _databaseService.SaveFacturaAsync(factura, medicinasSeleccionadas);
        factura.Id = facturaId;

        await Navigation.PushAsync(new FacturaPage(factura));
    }
}