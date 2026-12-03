using PruebaPrimerParcialMobile.Models;

namespace PruebaPrimerParcialMobile.Services;

public record CategoriaSugerida(string Nombre, string[] Productos);

public record TipoInfo(TipoLista Tipo, string Nombre, string Emoji, CategoriaSugerida[] Categorias)
{
    public string Etiqueta => $"{Emoji} {Nombre}";
}

public static class CatalogoSugerencias
{
    public static readonly IReadOnlyList<TipoInfo> Tipos =
    [
        new(TipoLista.Supermercado, "Supermercado", "🛒",
        [
            new("Lácteos", ["Leche", "Yogur", "Queso", "Mantequilla", "Huevos"]),
            new("Frutas y verduras", ["Manzanas", "Plátanos", "Tomates", "Cebolla", "Papas", "Lechuga"]),
            new("Despensa", ["Arroz", "Fideos", "Aceite", "Azúcar", "Sal", "Atún", "Café"]),
            new("Limpieza", ["Detergente", "Lavavajillas", "Papel higiénico", "Cloro"]),
            new("Antojos", ["Chocolate", "Papas fritas", "Helado", "Galletas"])
        ]),
        new(TipoLista.Farmacia, "Farmacia", "💊",
        [
            new("Medicamentos", ["Paracetamol", "Ibuprofeno", "Antigripal", "Antiácido", "Suero oral"]),
            new("Primeros auxilios", ["Curitas", "Alcohol", "Gasas", "Agua oxigenada", "Termómetro"]),
            new("Higiene", ["Pasta dental", "Cepillo de dientes", "Shampoo", "Desodorante", "Protector solar"]),
            new("Vitaminas", ["Vitamina C", "Multivitamínico", "Omega 3"])
        ]),
        new(TipoLista.Ferreteria, "Ferretería", "🔨",
        [
            new("Fijaciones", ["Clavos", "Tornillos", "Tacos", "Pernos", "Silicona"]),
            new("Herramientas", ["Martillo", "Destornillador", "Alicate", "Cinta métrica", "Llave inglesa"]),
            new("Electricidad", ["Focos LED", "Cinta aislante", "Extensión", "Enchufe", "Pilas"]),
            new("Pintura", ["Pintura", "Brocha", "Rodillo", "Lija", "Masking tape"])
        ]),
        new(TipoLista.Fiesta, "Fiesta", "🎉",
        [
            new("Bebidas", ["Gaseosas", "Agua", "Jugos", "Hielo", "Cerveza"]),
            new("Comida", ["Snacks", "Pizza", "Torta", "Bocaditos", "Salsas"]),
            new("Desechables", ["Vasos", "Platos", "Servilletas", "Cubiertos", "Bolsas de basura"]),
            new("Decoración", ["Globos", "Velas", "Serpentinas", "Guirnaldas", "Piñata"])
        ]),
        new(TipoLista.Mascotas, "Mascotas", "🐾",
        [
            new("Alimento", ["Croquetas", "Comida húmeda", "Premios"]),
            new("Higiene", ["Arena para gatos", "Shampoo para mascotas", "Bolsas para desechos"]),
            new("Salud", ["Antipulgas", "Desparasitante", "Vitaminas"]),
            new("Juguetes", ["Pelota", "Hueso de juguete", "Rascador"])
        ]),
        new(TipoLista.Otro, "Otro", "📝", [])
    ];

    public static TipoInfo Info(TipoLista tipo) =>
        Tipos.FirstOrDefault(t => t.Tipo == tipo) ?? Tipos[^1];
}
