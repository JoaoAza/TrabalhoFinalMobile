using Colecao.Dados;
using Colecao.Model;
using Colecao.ViewModel;

namespace Colecao.View;

public partial class FormularioPage : ContentPage
{
    private readonly FormularioViewModel modelo;
    private bool processando;
    public event EventHandler? Salvo;

    public FormularioPage(ColecaoDAO banco, Categoria categoria, ItemColecao? item)
    {
        InitializeComponent();
        Title = (item == null ? "Adicionar" : "Editar") + " • " + categoria;
        modelo = new FormularioViewModel(banco, categoria, item);
        BindingContext = modelo;
        concluido.IsChecked = modelo.Concluido;
        pendente.IsChecked = !modelo.Concluido;
    }

    private async void Cancelar_Clicked(object sender, EventArgs e)
    {
        if (processando) return;
        processando = true;
        try { await Navigation.PopModalAsync(); }
        finally { processando = false; }
    }

    private async void Salvar_Clicked(object sender, EventArgs e)
    {
        if (processando) return;
        processando = true;
        try
        {
            modelo.Concluido = concluido.IsChecked;
            string? erro = await modelo.Salvar();
            if (erro != null)
            {
                await DisplayAlertAsync("Confira os dados", erro, "OK");
                return;
            }
            await Navigation.PopModalAsync();
            Salvo?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex) { await DisplayAlertAsync("Erro ao salvar", ex.Message, "OK"); }
        finally { processando = false; }
    }
}
