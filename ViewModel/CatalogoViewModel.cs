using System.Collections.Generic;
using Catalogo3.Models;


namespace Catalogo3.ViewModel;

public class CatalogoViewModel
{
    public List<Producto> Productos { get; } = new()
    {
        new Producto
        {
            Nombre = "Mochila urbana",
            Descripcion = "Con espacio para laptop y cuadernos.",
            Precio = 499.00m,
            Detalle = "Mochila de uso diario con bolsillo frontal, compartimento acolchado para laptop y correas ajustables. Ideal para llevar todo a clases.",
            Foto = "mochilas.jpg.jpg"
        },
        new Producto
        {
            Nombre = "Libreta A5",
            Descripcion = "80 hojas rayadas con pasta dura.",
            Precio = 89.50m,
            Detalle = "Libreta tamaño A5 con 80 hojas rayadas, pasta dura y esquinas reforzadas. Perfecta para tomar apuntes en clase.",
            Foto = "cuadernos.jpg.jpg"
        },
        new Producto
        {
            Nombre = "Termo de acero",
            Descripcion = "Botella reutilizable de 500 ml.",
            Precio = 219.00m,
            Detalle = "Botella de acero inoxidable de 500 ml con tapa hermética. Reutilizable y fácil de limpiar, para llevar agua o café a donde vayas.",
            Foto = "termos.jpg.jpg"
        },
        new Producto
        {
            Nombre = "Audífonos inalámbricos",
            Descripcion = "Bluetooth con estuche de carga.",
            Precio = 349.00m,
            Detalle = "Audífonos con conexión Bluetooth, micrófono integrado y estuche de carga. Ideales para clases en línea y para escuchar música.",
            Foto = "audifonos.jpg"
        }
    };
}