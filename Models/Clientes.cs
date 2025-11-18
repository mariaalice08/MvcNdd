using System.ComponentModel.DataAnnotations;

namespace MvcNdd.Models
{
    public class Clientes
    {
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Senha { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateOnly DataNascimento { get; set; }

        [Required]
        public string PlanoPagamento { get; set; }
    }
}
