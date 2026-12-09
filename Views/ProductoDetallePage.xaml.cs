
using System.Globalization;
using Catalogo3.Models;
using Catalogo3.Services;

namespace Catalogo3.Views;

public partial class ProductoDetallePage : ContentPage, IQueryAttributable
{
    private int id;

    private string fotoAnterior = "";

    private string? fotoTemporal;

    private bool fotoElegida;

    public ProductoDetallePage()
    {
        InitializeComponent();

        Title = "Agregar producto";

        Foto.ItemsSource = new List<string>
        {
            "mochilas.jpg.jpg",
            "cuadernos.jpg.jpg",
            "termos.jpg.jpg",
            "audifonos.jpg"
        };

        Foto.SelectedIndex = 0;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("producto", out var dato) ||
            dato is not Producto p)
            return;

        id = p.Id;

        fotoAnterior = p.Foto;

        Title = "Editar producto";

        Nombre.Text = p.Nombre;
        Descripcion.Text = p.Descripcion;
        Detalle.Text = p.Detalle;

        Precio.Text = p.Precio.ToString(
            "0.00",
            CultureInfo.CurrentCulture);

        Foto.SelectedItem = p.Foto;

        VistaFoto.Source = p.FotoVisible;

        Eliminar.IsVisible = true;
    }

    private void AlCambiarFoto(object? sender, EventArgs e)
    {
        if (!fotoElegida && Foto.SelectedItem is string archivo)
        {
            VistaFoto.Source = archivo;
        }
    }

    private async void AlElegirFoto(object? sender, EventArgs e)
    {
        try
        {
            string? archivo = await FotosProducto.ElegirAsync();

            if (archivo == null)
                return;

            fotoTemporal = archivo;

            fotoElegida = true;

            VistaFoto.Source = archivo;

            Foto.SelectedItem = null;
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Error al elegir la foto",
                ex.Message,
                "Aceptar");
        }
    }

    private async void AlGuardar(object? sender, EventArgs e)
    {
        if (!Guardar.IsEnabled)
            return;

        var textoPrecio = Precio.Text?.Trim().Replace(',', '.');

        if (string.IsNullOrWhiteSpace(Nombre.Text) ||
            string.IsNullOrWhiteSpace(Descripcion.Text) ||
            string.IsNullOrWhiteSpace(Detalle.Text) ||
            !decimal.TryParse(
                textoPrecio,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out var importe) ||
            importe < 0 ||
            importe > 99999999.99m ||
            decimal.Round(importe, 2) != importe ||
            (!fotoElegida && Foto.SelectedItem is not string))
        {
            await DisplayAlert(
                "Revisa los datos",
                "Completa los campos y escribe un precio válido de hasta dos decimales.",
                "Aceptar");

            return;
        }

        string fotoFinal = fotoAnterior;

        if (!fotoElegida && Foto.SelectedItem is string seleccionada)
        {
            fotoFinal = seleccionada;
        }

        string fotoNueva = "";

        await EjecutarAsync(async () =>
        {
            if (fotoElegida && fotoTemporal != null)
            {
                fotoNueva = await FotosProducto.GuardarAsync(fotoTemporal);

                fotoFinal = fotoNueva;
            }

            var producto = new Producto
            {
                Id = id,
                Nombre = Nombre.Text!.Trim(),
                Descripcion = Descripcion.Text!.Trim(),
                Detalle = Detalle.Text!.Trim(),
                Precio = importe,
                Foto = fotoFinal
            };

            bool guardado;

            if (id == 0)
            {
                guardado = await ProductosSqlite.Instancia.Insertar(producto) > 0;
            }
            else
            {
                guardado = await ProductosSqlite.Instancia.Actualizar(producto);
            }

            if (!guardado)
            {
                if (fotoNueva != "")
                    FotosProducto.EliminarFoto(fotoNueva);

                throw new InvalidOperationException(
                    "No se pudo guardar el producto.");
            }

            if (fotoNueva != "" &&
                fotoAnterior.StartsWith("producto_", StringComparison.OrdinalIgnoreCase))
            {
                FotosProducto.EliminarFoto(fotoAnterior);
            }

            return true;
        });
    }

    private async void AlEliminar(object? sender, EventArgs e)
    {
        if (!Eliminar.IsEnabled || id == 0)
            return;

        await EjecutarAsync(async () =>
        {
            bool confirmar = await DisplayAlert(
                "Eliminar producto",
                "¿Deseas eliminar este producto?",
                "Eliminar",
                "Cancelar");

            if (!confirmar)
                return false;

            bool eliminado = await ProductosSqlite.Instancia.Eliminar(id);

            if (!eliminado)
            {
                throw new InvalidOperationException(
                    "El producto ya no existe.");
            }

            FotosProducto.EliminarFoto(fotoAnterior);

            return true;
        });
    }

    private async Task EjecutarAsync(Func<Task<bool>> operacion)
    {
        Guardar.IsEnabled = false;
        Eliminar.IsEnabled = false;

        try
        {
            if (await operacion())
            {
                await Shell.Current.GoToAsync("..");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "No se completó la operación",
                ex.Message,
                "Aceptar");
        }
        finally
        {
            Guardar.IsEnabled = true;
            Eliminar.IsEnabled = true;
        }
    }
}
