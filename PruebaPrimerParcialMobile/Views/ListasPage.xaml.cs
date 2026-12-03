using PruebaPrimerParcialMobile.Models;
using PruebaPrimerParcialMobile.Services;

namespace PruebaPrimerParcialMobile.Views;

public partial class ListasPage : ContentPage
{
    private readonly DatabaseService _db;

    public ListasPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarListasAsync();
    }

    private async Task CargarListasAsync()
    {
        ListasCollection.ItemsSource = await _db.GetListasAsync();
    }

    private async void OnAgregarListaClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ListaFormPage(_db, new Lista()));
    }

    private async void OnListaSeleccionada(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Lista lista) return;

        ListasCollection.SelectedItem = null;
        await Navigation.PushAsync(new ListaDetallePage(_db, lista));
    }

    private async void OnEditarListaInvoked(object? sender, EventArgs e)
    {
        if ((sender as SwipeItem)?.BindingContext is not Lista lista) return;
        await Navigation.PushAsync(new ListaFormPage(_db, lista));
    }

    private async void OnEliminarListaInvoked(object? sender, EventArgs e)
    {
        if ((sender as SwipeItem)?.BindingContext is not Lista lista) return;

        var ok = await DisplayAlertAsync("Eliminar",
            $"¿Eliminar la lista \"{lista.Nombre}\" y todos sus productos?", "Sí", "No");
        if (!ok) return;

        await _db.DeleteListaAsync(lista);
        await CargarListasAsync();
    }
}
