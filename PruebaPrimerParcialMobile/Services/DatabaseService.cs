using PruebaPrimerParcialMobile.Models;
using SQLite;

namespace PruebaPrimerParcialMobile.Services;

public class DatabaseService
{
    private const string DbName = "listas_compras.db";

    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

    private SQLiteAsyncConnection? _db;

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_db is not null) return _db;

        var path = Path.Combine(FileSystem.AppDataDirectory, DbName);
        _db = new SQLiteAsyncConnection(path, Flags);

        await _db.CreateTableAsync<Lista>();
        await _db.CreateTableAsync<Producto>();
        return _db;
    }

    public async Task<List<Lista>> GetListasAsync()
    {
        var db = await GetConnectionAsync();
        var listas = await db.Table<Lista>().OrderByDescending(l => l.FechaCreacion).ToListAsync();
        var productos = await db.Table<Producto>().ToListAsync();

        foreach (var lista in listas)
        {
            var items = productos.Where(p => p.ListaId == lista.Id).ToList();
            lista.TotalProductos = items.Count;
            lista.ProductosComprados = items.Count(p => p.Comprado);
            lista.Total = items.Sum(p => p.Subtotal);
        }
        return listas;
    }

    public async Task<int> SaveListaAsync(Lista lista)
    {
        var db = await GetConnectionAsync();
        return lista.Id == 0 ? await db.InsertAsync(lista) : await db.UpdateAsync(lista);
    }

    public async Task DeleteListaAsync(Lista lista)
    {
        var db = await GetConnectionAsync();
        await db.RunInTransactionAsync(conn =>
        {
            conn.Execute("DELETE FROM Productos WHERE ListaId = ?", lista.Id);
            conn.Delete(lista);
        });
    }

    public async Task<List<Producto>> GetProductosAsync(int listaId)
    {
        var db = await GetConnectionAsync();
        return await db.Table<Producto>()
                       .Where(p => p.ListaId == listaId)
                       .OrderBy(p => p.Prioridad)
                       .ThenBy(p => p.Nombre)
                       .ToListAsync();
    }

    public async Task<int> SaveProductoAsync(Producto producto)
    {
        var db = await GetConnectionAsync();
        return producto.Id == 0 ? await db.InsertAsync(producto) : await db.UpdateAsync(producto);
    }

    public async Task<int> DeleteProductoAsync(Producto producto)
    {
        var db = await GetConnectionAsync();
        return await db.DeleteAsync(producto);
    }

    public async Task DeleteProductosAsync(IEnumerable<Producto> productos)
    {
        var db = await GetConnectionAsync();
        var ids = productos.Select(p => p.Id).ToList();
        await db.RunInTransactionAsync(conn =>
        {
            foreach (var id in ids) conn.Delete<Producto>(id);
        });
    }
}
