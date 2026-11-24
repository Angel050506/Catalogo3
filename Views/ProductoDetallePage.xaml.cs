using System.Globalization;
using Catalogo3.Models;
using Catalogo3.Services;

namespace Catalogo3.Views;

public partial class ProductoDetallePage : ContentPage, IQueryAttributable
{
    private int id;
    public ProductoDetallePage()
    {
        InitializeComponent();
        Title = "Agregar producto";
        Foto.ItemsSource = new List<string> { "mochilas.jpg.jpg", "cuadernos.jpg.jpg", "termos.jpg.jpg" };
        Foto.SelectedIndex = 0;
    }
    // Con datos es edición. Sin datos conservamos el formulario nuevo.
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("producto", out var dato) || dato is not Producto p)
            return;
        id = p.Id;
        Title = "Editar producto";
        Nombre.Text = p.Nombre;
        Descripcion.Text = p.Descripcion;
        Detalle.Text = p.Detalle;
        Precio.Text = p.Precio.ToString("0.00", CultureInfo.CurrentCulture);
        Foto.SelectedItem = p.Foto;
        Eliminar.IsVisible = true;
    }
    private void AlCambiarFoto(object? sender, EventArgs e)
    {
        if (Foto.SelectedItem is string archivo)
            VistaFoto.Source = archivo;
    }
    private async void AlGuardar(object? sender, EventArgs e)
    {
        if (!Guardar.IsEnabled) return;
        var textoPrecio = Precio.Text?.Trim().Replace(',', '.');
        if (string.IsNullOrWhiteSpace(Nombre.Text) ||
        string.IsNullOrWhiteSpace(Descripcion.Text) ||
        string.IsNullOrWhiteSpace(Detalle.Text) ||
        !decimal.TryParse(textoPrecio, NumberStyles.AllowDecimalPoint,
        CultureInfo.InvariantCulture, out var importe) ||

       

importe < 0 || importe > 99999999.99m ||
decimal.Round(importe, 2) != importe ||
Foto.SelectedItem is not string archivo)
{
            await DisplayAlert("Revisa los datos",
            "Completa los campos y escribe un precio válido de hasta dos decimales.", "Aceptar");
            return;
        }
        var producto = new Producto
        {
            Id = id,
            Nombre = Nombre.Text.Trim(),
            Descripcion = Descripcion.Text.Trim(),
            Detalle = Detalle.Text.Trim(),
            Precio = importe,
            Foto = archivo
        };
        await EjecutarAsync(async () =>
        {
            // Id cero: todavía no hay fila. Otro Id: actualizamos esa fila.
            if (id == 0)
                await ProductosSqlite.Instancia.Insertar(producto);
            else if (!await ProductosSqlite.Instancia.Actualizar(producto))
                throw new InvalidOperationException("El producto ya no existe.");
            return true;
        });
    }
    private async void AlEliminar(object? sender, EventArgs e)
    {
        if (!Eliminar.IsEnabled || id == 0) return;
        await EjecutarAsync(async () =>
        {
            if (!await DisplayAlert("Eliminar producto", "¿Deseas eliminar este producto?",
            "Eliminar", "Cancelar"))
                return false;
            if (!await ProductosSqlite.Instancia.Eliminar(id))
                throw new InvalidOperationException("El producto ya no existe.");
            return true;
        });
    }
    private async Task EjecutarAsync(Func<Task<bool>> operacion)
    {
        Guardar.IsEnabled = Eliminar.IsEnabled = false;
        try
        {
            if (await operacion()) await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlert("No se completó la operación", ex.Message, "Aceptar");
        }
        finally
        {
            Guardar.IsEnabled = Eliminar.IsEnabled = true;
        }
    }
}