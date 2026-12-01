using SQLite;

namespace Colecao.Model;

public abstract class ItemColecao
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public bool Favorito { get; set; }
    public bool Concluido { get; set; }
}

public class Livro : ItemColecao
{
    public int Paginas { get; set; }
}

public class Filme : ItemColecao
{
    public int Minutos { get; set; }
}

public class Jogo : ItemColecao
{
    public int Horas { get; set; }
}
