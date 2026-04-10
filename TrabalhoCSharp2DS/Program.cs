using CodigoFilme.TrabalhoCSHarp;
class Program
{
    public static void Main(string[] args)
    {
      // Criando uma lista de categorias: 
   
       Categorias acao = new Categorias("Ação");
       Categorias drama = new Categorias("Drama"); 
       Categorias terror = new Categorias("Terror");
       Categorias suspense = new Categorias("Suspense");
       Categorias comedia = new Categorias ("Comédia");
       Categorias romance = new Categorias ("Romance");
       Categorias documentario = new Categorias ("Documentário");
       Categorias animacao = new Categorias ("Animação");
       Categorias thriller = new Categorias("Thriller");
       Categorias fantasia = new Categorias("Fantasia");
       Categorias ficcao  = new Categorias("Ficção Científica");

       // Criando uma lista de filmes: 

       Filme filme1 = new Filme("O Poderoso Chefão",175,drama);
       Filme filme2 = new Filme("As Branquelas",109,comedia);
       Filme filme3 = new Filme("Histórias Cruzadas",186,drama);
       Filme filme4 = new Filme("Invocação do Mal", 112, terror);
       Filme filme5 = new Filme("Amor a Toda Prova",118, romance);
       Filme filme6 = new Filme("Memento", 114, thriller);
       Filme filme7 = new Filme("Se7en", 127, thriller);
       Filme filme8 = new Filme ("Frankeinstein", 150, ficcao);
       Filme filme9 = new Filme("Donnie Darko",113, ficcao);
       Filme filme10 = new Filme("Shrek",90, animacao);
       Filme filme11 = new Filme("Coraline",100, animacao);
       Filme filme12 = new Filme("Edward Mãos de Tesoura",105, fantasia);
       Filme filme13 = new Filme("O Senhor dos Anéis: A Sociedade do Anel",188, fantasia);
       Filme filme14 = new Filme("O Senhor dos Anéis: As Duas torres",189, fantasia);
       Filme filme15 = new Filme("O Senhor dos Anéis: O Retorno do Rei",201, fantasia);
       Filme filme16 = new Filme("Velozes & Furiosos",106,acao);
       Filme filme17 = new Filme("A Hora do Rush",98,acao);
       Filme filme18 = new Filme("Karate Kid",140,acao);
       Filme filme19 = new Filme("Kung Fu Panda",92,animacao);
       Filme filme20 = new Filme("Os Outros",104,suspense);
       Filme filme21 = new Filme("Whiplash",107,drama);
       Filme filme22 = new Filme("Homem com H",129,documentario);
       Filme filme23 = new Filme("Cidade de Deus",130,drama);
       Filme filme24 = new Filme("Senna: O Brasileiro, O Herói, O Campeão",106,documentario);
       Filme filme25 = new Filme("Tropa de Elite",115,acao);
       Filme filme26 = new Filme("Agente Secreto",160,thriller);
       Filme filme27 = new Filme("Ainda Estou Aqui",127,drama);
       Filme filme28 = new Filme("O Chamado",107,terror);
       Filme filme29 = new Filme("Sexta-Feira 13",97,terror);    
       Filme filme30 = new Filme("Pânico",111,terror);

        // Funcao Exibir():
        //acao.ExibitCategoria();

       Console.WriteLine("---- LISTA DE FILMES ----"); 
       filme1.Exibir();
       filme2.Exibir();
       filme3.Exibir();
       filme4.Exibir();
       filme5.Exibir();
       filme6.Exibir();
       filme7.Exibir();
       filme8.Exibir();
       filme9.Exibir();
       filme10.Exibir();
       filme11.Exibir();
       filme12.Exibir();
       filme13.Exibir();
       filme14.Exibir();
       filme15.Exibir();
       filme16.Exibir();
       filme17.Exibir();
       filme18.Exibir();
       filme19.Exibir();
       filme20.Exibir();
       filme21.Exibir();
       filme22.Exibir();
       filme23.Exibir();
       filme24.Exibir();
       filme25.Exibir();
       filme26.Exibir();
       filme27.Exibir();
       filme28.Exibir();
       filme29.Exibir();
       filme30.Exibir();
    
    }
}