using Colecao.Dados;
using Colecao.ViewModel;

namespace Colecao.View;

public class PrincipalPage : FlyoutPage
{
    private readonly ColecaoDAO banco = new();

    public PrincipalPage()
    {
        FlyoutLayoutBehavior = FlyoutLayoutBehavior.Popover;
        var menu = new VerticalStackLayout { Padding = 20, Spacing = 12 };
        menu.Children.Add(new Label { Text = "Minha coleção", FontSize = 24 });
        AdicionarBotao(menu, "Início", AbrirInicio);
        foreach (Categoria categoria in Enum.GetValues<Categoria>())
            AdicionarBotao(menu, categoria.ToString(), () => AbrirCatalogo(categoria));

        Flyout = new ContentPage { Title = "Menu", Content = menu };
        AbrirInicio();
    }

    private static void AdicionarBotao(VerticalStackLayout menu, string texto, Action abrir)
    {
        var botao = new Button { Text = texto };
        botao.Clicked += (_, _) => abrir();
        menu.Children.Add(botao);
    }

    private void AbrirInicio()
    {
        var inicio = new InicioPage();
        inicio.AbrirCatalogo += (_, _) => AbrirCatalogo(Categoria.Livros);
        Detail = new NavigationPage(inicio);
        IsPresented = false;
    }

    private void AbrirCatalogo(Categoria categoria)
    {
        var abas = new TabbedPage { Title = "Catálogo" };
        foreach (Categoria tipo in Enum.GetValues<Categoria>())
        {
            var lista = new ListaPage(banco, tipo);
            abas.Children.Add(new NavigationPage(lista) { Title = tipo.ToString() });
        }
        abas.CurrentPage = abas.Children[(int)categoria];
        Detail = abas;
        IsPresented = false;
    }
}
