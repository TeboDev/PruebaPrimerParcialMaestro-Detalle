using PruebaPrimerParcialMobile.Helpers;
using PruebaPrimerParcialMobile.Services;
using SQLite;

namespace PruebaPrimerParcialMobile.Models;

[Table("Listas")]
public class Lista
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public TipoLista Tipo { get; set; } = TipoLista.Supermercado;

    public decimal Presupuesto { get; set; }

    [Ignore] public int TotalProductos { get; set; }
    [Ignore] public int ProductosComprados { get; set; }
    [Ignore] public decimal Total { get; set; }

    [Ignore] public string Resumen => $"{ProductosComprados}/{TotalProductos} comprados";
    [Ignore] public string TipoTexto => CatalogoSugerencias.Info(Tipo).Etiqueta;

    [Ignore] public bool TienePresupuesto => Presupuesto > 0;
    [Ignore] public double ProgresoPresupuesto => PresupuestoHelper.Progreso(Total, Presupuesto);
    [Ignore] public Color ColorPresupuesto => PresupuestoHelper.ColorPara(Total, Presupuesto);
    [Ignore] public string TextoPresupuesto => PresupuestoHelper.Texto(Total, Presupuesto);
}
