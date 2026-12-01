using Colecao.Dados;
using Colecao.Model;
using Colecao.ViewModel;

namespace Colecao.View;

public partial class ListaPage : ContentPage
{
    private readonly ListaViewModel modelo;
    private readonly ColecaoDAO banco;
    private bool ocupado;

    public ListaPage(ColecaoDAO banco, Categoria categoria)
    {
        this.banco = banco;
        modelo = new ListaViewModel(banco, categoria);
        InitializeComponent();
        BindingContext = modelo;
        Title = categoria.ToString();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try { await modelo.Carregar(); }
        catch (Exception ex) { await DisplayAlertAsync("Erro de leitura", ex.Message, "OK"); }
    }

    private void Menu_Clicked(object sender, EventArgs e)
    {
        if (Window?.Page is FlyoutPage principal)
            principal.IsPresented = true;
    }

    private void Busca_TextChanged(object sender, TextChangedEventArgs e)
        => modelo.Filtrar(e.NewTextValue ?? "");

    private async void Novo_Clicked(object sender, EventArgs e) => await AbrirFormulario(null);

    private async void Editar_Clicked(object sender, EventArgs e)
        => await AbrirFormulario((ItemColecao)((Button)sender).BindingContext);

    private async Task AbrirFormulario(ItemColecao? item)
    {
        if (ocupado) return;
        ocupado = true;
        try
        {
            var pagina = new FormularioPage(banco, modelo.CategoriaAtual, item);
            pagina.Salvo += async (_, _) =>
            {
                try { await modelo.Carregar(); await Avisar("Item salvo."); }
                catch (Exception ex) { await DisplayAlertAsync("Erro de leitura", ex.Message, "OK"); }
            };
            await Navigation.PushModalAsync(new NavigationPage(pagina));
        }
        finally { ocupado = false; }
    }

    private async void Excluir_Clicked(object sender, EventArgs e)
    {
        if (ocupado) return;
        ocupado = true;
        try
        {
            var item = (ItemColecao)((Button)sender).BindingContext;
            if (await DisplayAlertAsync("Excluir item", $"Excluir “{item.Titulo}”?", "Excluir", "Cancelar"))
            {
                await modelo.Excluir(item);
                await Avisar("Item excluído.");
            }
        }
        catch (Exception ex) { await DisplayAlertAsync("Erro ao excluir", ex.Message, "OK"); }
        finally { ocupado = false; }
    }

    private async Task Avisar(string mensagem)
    {
#if ANDROID
        Android.Widget.Toast.MakeText(Android.App.Application.Context, mensagem,
            Android.Widget.ToastLength.Short)?.Show();
        await Task.CompletedTask;
#else
        aviso.Text = mensagem;
        aviso.IsVisible = true;
        await Task.Delay(1800);
        aviso.IsVisible = false;
#endif
    }
}
