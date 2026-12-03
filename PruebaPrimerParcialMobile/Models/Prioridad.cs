namespace PruebaPrimerParcialMobile.Models;

public enum Prioridad
{
    Imprescindible = 0,
    SiHayOferta = 1,
    Capricho = 2
}

public static class PrioridadExtensions
{
    public static readonly Prioridad[] Todas = [Prioridad.Imprescindible, Prioridad.SiHayOferta, Prioridad.Capricho];

    public static string Texto(this Prioridad p) => p switch
    {
        Prioridad.Imprescindible => "🚨 Imprescindible",
        Prioridad.SiHayOferta => "🏷️ Si hay oferta",
        Prioridad.Capricho => "🍫 Capricho",
        _ => p.ToString()
    };

    public static Color Color(this Prioridad p) => p switch
    {
        Prioridad.Imprescindible => Microsoft.Maui.Graphics.Color.FromArgb("#C62828"),
        Prioridad.SiHayOferta => Microsoft.Maui.Graphics.Color.FromArgb("#EF6C00"),
        Prioridad.Capricho => Microsoft.Maui.Graphics.Color.FromArgb("#8E24AA"),
        _ => Colors.Gray
    };
}
