
namespace Catalogo3.Services;

public static class FotosProducto
{
    private static string CarpetaFotos =>
        Path.Combine(FileSystem.AppDataDirectory, "fotos_productos");

    public static string Resolver(string foto)
    {
        if (string.IsNullOrWhiteSpace(foto))
            return "";

        if (foto.StartsWith("producto_", StringComparison.OrdinalIgnoreCase))
            return Path.Combine(CarpetaFotos, foto);

        return foto;
    }

    public static async Task<string?> ElegirAsync()
    {
        var opciones = new PickOptions
        {
            PickerTitle = "Selecciona una foto de producto",
            FileTypes = FilePickerFileType.Images
        };

        var archivo = await FilePicker.Default.PickAsync(opciones);

        if (archivo == null)
            return null;

        string extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();

        if (extension != ".jpg" &&
            extension != ".jpeg" &&
            extension != ".png")
        {
            throw new InvalidOperationException(
                "Solo se aceptan imágenes JPG o PNG.");
        }

        using var stream = await archivo.OpenReadAsync();

        if (stream.Length > 15 * 1024 * 1024)
        {
            throw new InvalidOperationException(
                "La imagen no debe superar los 15 MB.");
        }

        string temporal = Path.Combine(
            FileSystem.CacheDirectory,
            Guid.NewGuid().ToString("N") + extension);

        using var destino = File.Create(temporal);

        await stream.CopyToAsync(destino);

        return temporal;
    }

    public static async Task<string> GuardarAsync(string temporal)
    {
        Directory.CreateDirectory(CarpetaFotos);

        string extension = Path.GetExtension(temporal);

        string nombre = "producto_" +
            Guid.NewGuid().ToString("N") +
            extension;

        string destino = Path.Combine(CarpetaFotos, nombre);

        File.Copy(temporal, destino);

        await Task.CompletedTask;

        return nombre;
    }

    public static void EliminarFoto(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            return;

        if (!nombre.StartsWith("producto_", StringComparison.OrdinalIgnoreCase))
            return;

        string ruta = Path.Combine(CarpetaFotos, nombre);

        if (File.Exists(ruta))
            File.Delete(ruta);
    }
}
