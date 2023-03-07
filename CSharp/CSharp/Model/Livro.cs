using CSharp.model;

namespace CSharp.Model
{
    public class Livro
    {
        private int Id { get; set; }
        private int AutorId { get; set; }
        private string Titulo { get; set; }
        private int Ano { get; set; }
        private decimal Preco { get; set; }
        private string Genero { get; set; }
        private Autor autor { get; set; }  


    }
}
