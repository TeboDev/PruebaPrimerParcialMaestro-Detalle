using System.ComponentModel;
using PruebaPrimerParcialMobile.Helpers;
using PruebaPrimerParcialMobile.Models;
using PruebaPrimerParcialMobile.Services;

namespace PruebaPrimerParcialMobile.Views;

public partial class ListaDetallePage : ContentPage
{
    private readonly DatabaseService _db;
    private readonly Lista _lista;
    private List<Producto> _productos = [];

    private bool? _estabaExcedido;

    public ListaDetallePage(DatabaseService db, Lista lista)
    {
        InitializeComponent();
        _db = db;
        _lista = lista;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        Title = _lista.Nombre;
        TipoLabel.Text = _lista.TipoTexto;

        await CargarProductosAsync();

        var excedido = EstaExcedido;
        if (_estabaExcedido == false && excedido && CaprichosPendientes.Count > 0)
            await SugerirQuitarCaprichosAsync();
        _estabaExcedido = excedido;
    }

    private decimal Total => _productos.Sum(p => p.Subtotal);
    private bool EstaExcedido => _lista.TienePresupuesto && Total > _lista.Presupuesto;

    private List<Producto> CaprichosPendientes =>
        _productos.Where(p => p.Prioridad == Prioridad.Capricho && !p.Comprado).ToList();

    private async Task CargarProductosAsync()
    {
        foreach (var p in _productos) p.PropertyChanged -= OnProductoPropertyChanged;

        _productos = await _db.GetProductosAsync(_lista.Id);

        foreach (var p in _productos) p.PropertyChanged += OnProductoPropertyChanged;

        ProductosCollection.ItemsSource = _productos;
        ActualizarTotales();
    }

    private async void OnProductoPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(Producto.Comprado) || sender is not Producto producto) return;

        await _db.SaveProductoAsync(producto);
        ActualizarTotales();
    }

    private void ActualizarTotales()
    {
        var total = Total;
        var comprado = _productos.Where(p => p.Comprado).Sum(p => p.Subtotal);

        TotalCompradoLabel.Text = $"${comprado:N2}";
        TotalPendienteLabel.Text = $"${total - comprado:N2}";
        TotalLabel.Text = $"${total:N2}";

        var color = PresupuestoHelper.ColorPara(total, _lista.Presupuesto);
        PresupuestoBar.IsVisible = _lista.TienePresupuesto;
        PresupuestoBar.Progress = PresupuestoHelper.Progreso(total, _lista.Presupuesto);
        PresupuestoBar.ProgressColor = color;
        PresupuestoLabel.Text = PresupuestoHelper.Texto(total, _lista.Presupuesto);
        PresupuestoLabel.TextColor = _lista.TienePresupuesto ? color : Colors.Gray;

        ExcesoBanner.IsVisible = EstaExcedido;
        if (!EstaExcedido) return;

        var exceso = total - _lista.Presupuesto;
        var caprichos = CaprichosPendientes;
        var ahorro = caprichos.Sum(p => p.Subtotal);

        QuitarCaprichosButton.IsVisible = caprichos.Count > 0;
        QuitarCaprichosButton.Text = $"🍫 Quitar {caprichos.Count} capricho(s) · ahorras ${ahorro:N2}";
        ExcesoLabel.Text = caprichos.Count > 0
            ? $"Te pasaste del presupuesto por ${exceso:N2}. ¿Y si quitas los caprichos?"
            : $"Te pasaste del presupuesto por ${exceso:N2}. No quedan caprichos por quitar 😅";
    }

    private async Task SugerirQuitarCaprichosAsync()
    {
        var caprichos = CaprichosPendientes;
        if (caprichos.Count == 0) return;

        var exceso = Total - _lista.Presupuesto;
        var ahorro = caprichos.Sum(p => p.Subtotal);
        var detalle = string.Join("\n", caprichos.Select(p => $"• {p.Nombre} (${p.Subtotal:N2})"));
        var resultado = ahorro >= exceso
            ? "¡y volverías a estar dentro del presupuesto! 🎉"
            : $"aunque seguirías pasado por ${exceso - ahorro:N2}.";

        var quitar = await DisplayAlertAsync("💸 ¡Te pasaste del presupuesto!",
            $"Te pasaste por ${exceso:N2}.\n\nPodrías quitar estos caprichos:\n{detalle}\n\n" +
            $"Ahorrarías ${ahorro:N2}, {resultado}",
            "Quitar caprichos", "Mantenerlos");
        if (!quitar) return;

        await _db.DeleteProductosAsync(caprichos);
        await CargarProductosAsync();
        _estabaExcedido = EstaExcedido;
    }

    private async void OnQuitarCaprichosClicked(object? sender, EventArgs e) => await SugerirQuitarCaprichosAsync();

    private async void OnEditarListaClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ListaFormPage(_db, _lista));
    }

    private async void OnAgregarProductoClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductoFormPage(_db, _lista, new Producto { ListaId = _lista.Id },
            _productos.Select(p => p.Nombre)));
    }

    private async void OnProductoTapped(object? sender, TappedEventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is not Producto producto) return;

        await Navigation.PushAsync(new ProductoFormPage(_db, _lista, producto, []));
    }

    private async void OnEliminarProductoInvoked(object? sender, EventArgs e)
    {
        if ((sender as SwipeItem)?.BindingContext is not Producto producto) return;

        var ok = await DisplayAlertAsync("Eliminar", $"¿Eliminar \"{producto.Nombre}\"?", "Sí", "No");
        if (!ok) return;

        await _db.DeleteProductoAsync(producto);
        await CargarProductosAsync();
        _estabaExcedido = EstaExcedido;
    }
}
