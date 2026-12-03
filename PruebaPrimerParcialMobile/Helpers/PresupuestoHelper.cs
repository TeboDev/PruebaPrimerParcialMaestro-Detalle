namespace PruebaPrimerParcialMobile.Helpers;

public static class PresupuestoHelper
{
    private static readonly Color Verde = Color.FromArgb("#43A047");
    private static readonly Color Amarillo = Color.FromArgb("#FDD835");
    private static readonly Color Rojo = Color.FromArgb("#E53935");

    public static double Progreso(decimal total, decimal presupuesto) =>
        presupuesto <= 0 ? 0 : Math.Clamp((double)(total / presupuesto), 0, 1);

    public static Color ColorPara(decimal total, decimal presupuesto)
    {
        if (presupuesto <= 0) return Colors.Gray;

        var r = (double)(total / presupuesto);
        if (r <= 0.40) return Verde;
        if (r <= 0.75) return Mezclar(Verde, Amarillo, (r - 0.40) / 0.35);
        if (r < 1.00) return Mezclar(Amarillo, Rojo, (r - 0.75) / 0.25);
        return Rojo;
    }

    public static string Texto(decimal total, decimal presupuesto)
    {
        if (presupuesto <= 0) return "Sin presupuesto";
        var restante = presupuesto - total;
        return restante >= 0
            ? $"${total:N2} de ${presupuesto:N2} · quedan ${restante:N2}"
            : $"${total:N2} de ${presupuesto:N2} · ¡te pasaste ${-restante:N2}!";
    }

    private static Color Mezclar(Color a, Color b, double t)
    {
        var f = (float)Math.Clamp(t, 0, 1);
        return new Color(a.Red + (b.Red - a.Red) * f,
                         a.Green + (b.Green - a.Green) * f,
                         a.Blue + (b.Blue - a.Blue) * f);
    }
}
