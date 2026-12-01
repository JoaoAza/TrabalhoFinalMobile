using Colecao.Dados;
using Colecao.Model;

namespace Colecao.ViewModel;

public class FormularioViewModel
{
    private readonly ColecaoDAO banco;
    private readonly Categoria categoria;
    private readonly int id;
    public string Titulo { get; set; }
    public string Numero { get; set; }
    public bool Favorito { get; set; }
    public bool Concluido { get; set; }

    public string Unidade => categoria switch
    {
        Categoria.Livros => "Número de páginas",
        Categoria.Filmes => "Duração em minutos",
        _ => "Duração estimada em horas"
    };

    public FormularioViewModel(ColecaoDAO banco, Categoria categoria, ItemColecao? item)
    {
        this.banco = banco;
        this.categoria = categoria;
        id = item?.Id ?? 0;
        Titulo = item?.Titulo ?? "";
        Favorito = item?.Favorito ?? false;
        Concluido = item?.Concluido ?? false;
        Numero = item switch
        {
            Livro livro => livro.Paginas.ToString(),
            Filme filme => filme.Minutos.ToString(),
            Jogo jogo => jogo.Horas.ToString(),
            _ => ""
        };
    }

    public async Task<string?> Salvar()
    {
        if (string.IsNullOrWhiteSpace(Titulo))
            return "Digite o título.";
        if (!int.TryParse(Numero, out int valor) || valor < 1)
            return "Digite um número inteiro maior que zero.";

        ItemColecao item = categoria switch
        {
            Categoria.Livros => new Livro { Paginas = valor },
            Categoria.Filmes => new Filme { Minutos = valor },
            _ => new Jogo { Horas = valor }
        };
        item.Id = id;
        item.Titulo = Titulo.Trim();
        item.Favorito = Favorito;
        item.Concluido = Concluido;
        await banco.Salvar(item);
        return null;
    }
}
