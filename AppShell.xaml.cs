using Catalogo3.Views;

namespace Catalogo3;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("producto-detalle", typeof(ProductoDetallePage));
    }
}