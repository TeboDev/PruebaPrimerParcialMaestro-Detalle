using PruebaPrimerParcialMobile.Helpers;
using PruebaPrimerParcialMobile.Models;
using PruebaPrimerParcialMobile.Services;

namespace PruebaPrimerParcialMobile.Views;

public partial class ListaFormPage : ContentPage
{
    private readonly DatabaseService _db;
    private readonly Lista _lista;

    public ListaFormPage(DatabaseService db, Lista lista)
    {
        InitializeComponent();
        _db = db;
        _lista = lista;

        Title = lista.Id == 0 ? "Nueva lista" : "Editar lista";

        TipoPicker.ItemsSource = CatalogoSugerencias.Tipos.Select(t => t.Etiqueta).ToList();
        TipoPicker.SelectedIndex = CatalogoSugerencias.Tipos.ToList().FindIndex(t => t.Tipo == lista.Tipo);

        NombreEntry.Text = lista.Nombre;
        PresupuestoEntry.Text = lista.Presupuesto > 0 ? Numeros.ATexto(lista.Presupuesto) : string.Empty;
    }

    private TipoLista TipoSeleccionado =>
        TipoPicker.SelectedIndex >= 0 ? CatalogoSugerencias.Tipos[TipoPicker.SelectedIndex].Tipo : TipoLista.Otro;

    private void OnTipoCambiado(object? sender, EventArgs e)
    {
        var info = CatalogoSugerencias.Info(TipoSeleccionado);
        CategoriasLabel.Text = info.Categorias.Length == 0
            ? "Sin sugerencias para este tipo."
            : "Categorías sugeridas: " + string.Join(", ", info.Categorias.Select(c => c.Nombre));
    }

    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        var nombre = NombreEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(nombre))
        {
            await DisplayAlertAsync("Validación", "Ingresa el nombre de la lista.", "OK");
            return;
        }

        decimal presupuesto = 0;
        if (!string.IsNullOrWhiteSpace(PresupuestoEntry.Text) &&
            (!Numeros.TryParseDecimal(PresupuestoEntry.Text, out presupuesto) || presupuesto < 0))
        {
            await DisplayAlertAsync("Validación", "Ingresa un presupuesto válido (ej: 50.00).", "OK");
            return;
        }

        _lista.Nombre = nombre;
        _lista.Tipo = TipoSeleccionado;
        _lista.Presupuesto = presupuesto;

        await _db.SaveListaAsync(_lista);
        await Navigation.PopAsync();
    }

    private async void OnCancelarClicked(object? sender, EventArgs e) => await Navigation.PopAsync();
}
