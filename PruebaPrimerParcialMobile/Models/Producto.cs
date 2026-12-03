using System.ComponentModel;
using System.Runtime.CompilerServices;
using SQLite;

namespace PruebaPrimerParcialMobile.Models;

[Table("Productos")]
public class Producto : INotifyPropertyChanged
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed, NotNull]
    public int ListaId { get; set; }

    [NotNull, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public int Cantidad { get; set; } = 1;

    public decimal Precio { get; set; }

    public Prioridad Prioridad { get; set; } = Prioridad.Imprescindible;

    private bool _comprado;
    public bool Comprado
    {
        get => _comprado;
        set
        {
            if (_comprado == value) return;
            _comprado = value;
            OnPropertyChanged();
        }
    }

    [Ignore] public decimal Subtotal => Cantidad * Precio;
    [Ignore] public string PrioridadTexto => Prioridad.Texto();
    [Ignore] public Color PrioridadColor => Prioridad.Color();

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
