using System.Collections.ObjectModel;
using Catalogo3.Models;
using Catalogo3.Services;
namespace Catalogo3.ViewModels;

public class CatalogoViewModel
{
    // ObservableCollection notifica a la lista cuando cambian sus elementos.
    public ObservableCollection<Producto> Productos { get; } = new();
    public async Task CargarAsync()
    {
        var productos = await ProductosSqlite.Instancia.Consultar();
        Productos.Clear();
        foreach (var producto in productos)
            Productos.Add(producto);
    }
}