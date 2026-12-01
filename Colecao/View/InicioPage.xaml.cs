namespace Colecao.View;

public partial class InicioPage : ContentPage
{
    public event EventHandler? AbrirCatalogo;
    public InicioPage() => InitializeComponent();
    private void Catalogo_Clicked(object sender, EventArgs e) => AbrirCatalogo?.Invoke(this, e);
    private void Menu_Clicked(object sender, EventArgs e)
    {
        if (Window?.Page is FlyoutPage principal)
            principal.IsPresented = true;
    }
}
