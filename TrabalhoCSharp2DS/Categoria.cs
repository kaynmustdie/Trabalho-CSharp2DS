using System;

namespace CodigoFilme.TrabalhoCSHarp

{
    public class Categorias
    {
        // get -> retorna um valor
        public string Nome { get; }

        public override string ToString()
        {
            return Nome;
        }

        public Categorias (string nome)
        {
            Nome = nome;
        }

        
    }
}