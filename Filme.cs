public class Filme : Midia
{
    private Categoria Genero;

    public Filme(string titulo, int duracao, Categoria genero)
        : base(titulo, duracao)
    {
        Genero = genero;
    }

    public void ExibirFilme()
    {
        Console.WriteLine("Filme:" + Titulo +
                          " | Duracao:" + Duracao +
                          " min | Genero: " + Genero.GetNome());
    }
}