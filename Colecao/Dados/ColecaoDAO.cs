using Colecao.Model;
using SQLite;

namespace Colecao.Dados;

public class ColecaoDAO
{
    private readonly SQLiteAsyncConnection banco;
    private readonly Task tabelasProntas;

    public ColecaoDAO()
    {
        string caminho = Path.Combine(FileSystem.AppDataDirectory, "colecao.db3");
        banco = new SQLiteAsyncConnection(caminho);
        tabelasProntas = CriarTabelas();
    }

    private async Task CriarTabelas()
    {
        await banco.CreateTableAsync<Livro>();
        await banco.CreateTableAsync<Filme>();
        await banco.CreateTableAsync<Jogo>();
    }

    public async Task<List<T>> Listar<T>() where T : ItemColecao, new()
    {
        await tabelasProntas;
        return await banco.Table<T>().OrderBy(item => item.Titulo).ToListAsync();
    }

    public async Task Salvar(ItemColecao item)
    {
        await tabelasProntas;
        if (item.Id == 0)
            await banco.InsertAsync(item);
        else
            await banco.UpdateAsync(item);
    }

    public async Task Excluir(ItemColecao item)
    {
        await tabelasProntas;
        await banco.DeleteAsync(item);
    }
}
