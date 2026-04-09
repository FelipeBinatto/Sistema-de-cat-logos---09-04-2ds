using System;

public class Midia
{
    //Inicialize Titulo com string vazia para eliminar aviso
    protected string Titulo = "";  
    protected int Duracao;

    public Midia(string titulo, int duracao)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            Console.WriteLine("Titulo invalido");
        }

        if (duracao <= 0)
        {
            Console.WriteLine("Duracao invalida");
        }

        //Atribuição do construtor mantém funcionalidade
        Titulo = titulo;
        Duracao = duracao;
    }

    public void Exibir()
    {
        Console.WriteLine("Titulo:" + Titulo + " | Duracao:" + Duracao + " min");
    }
}