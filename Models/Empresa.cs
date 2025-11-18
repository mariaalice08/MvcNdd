using System.ComponentModel.DataAnnotations;

namespace MvcNdd.Models
{
    public class Empresa
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A razão social é obrigatória.")]
        [StringLength(150)]
        public string RazaoSocial { get; set; }

        [Required(ErrorMessage = "O CNPJ é obrigatório.")]
        [RegularExpression(@"^\d{14}$", ErrorMessage = "O CNPJ deve conter 14 números.")]
        public string CNPJ { get; set; }

        [Required(ErrorMessage = "O ISS é obrigatório.")]
        public string ISS { get; set; }

        [Required(ErrorMessage = "O ramo de atuação é obrigatório.")]
        [StringLength(100)]
        public string RamoAtuacao { get; set; }
    }
}
