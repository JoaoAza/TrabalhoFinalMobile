using Colecao.Dados;
using Colecao.Model;
using System.Collections.ObjectModel;

namespace Colecao.ViewModel;

public enum Categoria { Livros, Filmes, Jogos }

public class ListaViewModel
{
    private readonly ColecaoDAO banco;
    private List<ItemColecao> registros = new();
    private string busca = "";

    public Categoria CategoriaAtual { get; }
    public ObservableCollection<ItemColecao> Itens { get; } = new();

    public ListaViewModel(ColecaoDAO banco, Categoria categoria)
    {
        this.banco = banco;
        CategoriaAtual = categoria;
    }

    public async Task Carregar()
    {
        IEnumerable<ItemColecao> resultado;
        switch (CategoriaAtual)
        {
            case Categoria.Livros: resultado = await banco.Listar<Livro>(); break;
            case Categoria.Filmes: resultado = await banco.Listar<Filme>(); break;
            default: resultado = await banco.Listar<Jogo>(); break;
        }
        registros = resultado.ToList();
        Filtrar(busca);
    }

    public void Filtrar(string texto)
    {
        busca = texto.Trim();
        Itens.Clear();
        foreach (var item in registros)
            if (item.Titulo.Contains(busca, StringComparison.CurrentCultureIgnoreCase)
                || item.Id.ToString() == busca)
                Itens.Add(item);
    }

    public async Task Excluir(ItemColecao item)
    {
        await banco.Excluir(item);
        await Carregar();
    }
}
