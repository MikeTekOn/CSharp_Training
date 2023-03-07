using System.ComponentModel.DataAnnotations;

namespace CSharp.model
{
    public class Autor
    {
        private int Id { get; set; }

        [Required]
        private string Nome { get; set; }

        
    }
}
