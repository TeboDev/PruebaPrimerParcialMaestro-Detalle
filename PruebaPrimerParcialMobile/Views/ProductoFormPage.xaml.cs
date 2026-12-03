using Microsoft.Maui.Layouts;
using PruebaPrimerParcialMobile.Helpers;
using PruebaPrimerParcialMobile.Models;
using PruebaPrimerParcialMobile.Services;

namespace PruebaPrimerParcialMobile.Views;

public partial class ProductoFormPage : ContentPage
{
    private readonly DatabaseService _db;
    private readonly Producto _producto;

    public ProductoFormPage(DatabaseService db, Lista lista, Producto producto, IEnumerable<string> nombresExistentes)
    {
        InitializeComponent();
        _db = db;
        _producto = producto;

        Title = producto.Id == 0 ? "Nuevo producto" : "Editar producto";

        PrioridadPicker.ItemsSource = PrioridadExtensions.Todas.Select(p => p.Texto()).ToList();
        PrioridadPicker.SelectedIndex = Array.IndexOf(PrioridadExtensions.Todas, producto.Prioridad);

        NombreEntry.Text = producto.Nombre;
        CantidadEntry.Text = producto.Cantidad.ToString();
        CantidadStepper.Value = producto.Cantidad;
        PrecioEntry.Text = producto.Id == 0 ? string.Empty : Numeros.ATexto(producto.Precio);
        CompradoCheck.IsChecked = producto.Comprado;
        ActualizarSubtotal();

        if (producto.Id == 0)
            CargarSugerencias(lista.Tipo, nombresExistentes);
        else
            SugerenciasPanel.IsVisible = false;
    }

    private void CargarSugerencias(TipoLista tipo, IEnumerable<string> nombresExistentes)
    {
        var info = CatalogoSugerencias.Info(tipo);
        var existentes = new HashSet<string>(nombresExistentes, StringComparer.OrdinalIgnoreCase);
        var categorias = info.Categorias
            .Select(c => (c.Nombre, Productos: c.Productos.Where(p => !existentes.Contains(p)).ToList()))
            .Where(c => c.Productos.Count > 0)
            .ToList();

        if (categorias.Count == 0)
        {
            SugerenciasPanel.IsVisible = false;
            return;
        }

        SugerenciasTitulo.Text = $"Sugerencias para {info.Etiqueta}";

        foreach (var (categoria, productos) in categorias)
        {
            SugerenciasContenedor.Add(new Label { Text = categoria, FontSize = 13, TextColor = Colors.Gray });

            var chips = new FlexLayout { Wrap = FlexWrap.Wrap };
            foreach (var nombre in productos)
            {
                var chip = new Button
                {
                    Text = nombre,
                    FontSize = 13,
                    Padding = new Thickness(12, 0),
                    HeightRequest = 34,
                    Margin = new Thickness(0, 0, 6, 6),
                    CornerRadius = 17,
                    BackgroundColor = Color.FromArgb("#EDE7F6"),
                    TextColor = Color.FromArgb("#512BD4")
                };
                chip.Clicked += (_, _) =>
                {
                    NombreEntry.Text = nombre;
                    PrecioEntry.Focus();
                };
                chips.Add(chip);
            }
            SugerenciasContenedor.Add(chips);
        }
    }

    private void OnStepperValueChanged(object? sender, ValueChangedEventArgs e)
    {
        var valor = ((int)e.NewValue).ToString();
        if (CantidadEntry.Text != valor) CantidadEntry.Text = valor;
    }

    private void OnCantidadTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (int.TryParse(e.NewTextValue, out var cant) && cant >= 1 && cant <= CantidadStepper.Maximum)
            CantidadStepper.Value = cant;
        ActualizarSubtotal();
    }

    private void OnPrecioTextChanged(object? sender, TextChangedEventArgs e) => ActualizarSubtotal();

    private void ActualizarSubtotal()
    {
        int.TryParse(CantidadEntry.Text, out var cant);
        Numeros.TryParseDecimal(PrecioEntry.Text, out var precio);
        SubtotalLabel.Text = $"Subtotal: ${cant * precio:N2}";
    }

    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        var nombre = NombreEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(nombre))
        {
            await DisplayAlertAsync("Validación", "Ingresa el nombre del producto.", "OK");
            return;
        }
        if (!int.TryParse(CantidadEntry.Text, out var cantidad) || cantidad < 1)
        {
            await DisplayAlertAsync("Validación", "La cantidad debe ser un número entero mayor a 0.", "OK");
            return;
        }
        if (!Numeros.TryParseDecimal(PrecioEntry.Text, out var precio) || precio < 0)
        {
            await DisplayAlertAsync("Validación", "Ingresa un precio válido (ej: 2.50).", "OK");
            return;
        }

        _producto.Nombre = nombre;
        _producto.Cantidad = cantidad;
        _producto.Precio = precio;
        _producto.Prioridad = PrioridadPicker.SelectedIndex >= 0
            ? PrioridadExtensions.Todas[PrioridadPicker.SelectedIndex]
            : Prioridad.Imprescindible;
        _producto.Comprado = CompradoCheck.IsChecked;

        await _db.SaveProductoAsync(_producto);
        await Navigation.PopAsync();
    }

    private async void OnCancelarClicked(object? sender, EventArgs e) => await Navigation.PopAsync();
}
