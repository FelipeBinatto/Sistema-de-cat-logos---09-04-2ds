class Program
{
    static void Main(string[] args)
    {
        Categoria acao = new Categoria("Ação");
        Categoria ficcao = new Categoria("Ficção");

        
        Filme f1 = new Filme(" Interestelar", 169, ficcao);
        Filme f2 = new Filme(" Homem-Aranha 2", 127, acao);
        Filme f3 = new Filme(" Harry Potter e o Cálice de Fogo", 157, ficcao);

        f1.ExibirFilme();
        f2.ExibirFilme();
        f3.ExibirFilme();
    }
}