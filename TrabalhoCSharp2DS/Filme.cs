using System;

namespace CodigoFilme.TrabalhoCSHarp
{
    public class Filme
    {
        public string Titulo { get; }
        public int Duracao { get; }

        public Categorias Genero { get; }

        //Construtor:

        public Filme (string titulo, int duracao, Categorias genero)
        {
            Titulo = titulo;
            Duracao = duracao;
            Genero = genero;    
        }
        public void Exibir()
        {
         Console.WriteLine($"Filme: [{Titulo}] | Duração: [{Duracao}]min | Gênero: [{Genero}]");
         
        }
    }
}