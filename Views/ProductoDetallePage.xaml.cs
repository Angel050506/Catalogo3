using System.Collections.Generic;
using Catalogo3.Models;

namespace Catalogo3.Views;

public partial class ProductoDetallePage : ContentPage, IQueryAttributable
{
    public ProductoDetallePage()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("producto", out var valor)
            && valor is Producto producto)
        {
          
            BindingContext = producto;
        }
    }
}