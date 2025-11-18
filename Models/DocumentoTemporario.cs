using System.ComponentModel.DataAnnotations;

namespace MvcNdd.Models
{
    public class DocumentoTemporario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A data de criação é obrigatória.")]
        [DataType(DataType.Date)]
        public DateTime DataCriacao { get; set; }

        [Required(ErrorMessage = "A data de upload é obrigatória.")]
        [DataType(DataType.Date)]
        public DateTime DataUpload { get; set; }

        [Required(ErrorMessage = "O nome do arquivo é obrigatório.")]
        [StringLength(200)]
        public string NomeArquivo { get; set; }

        [Required(ErrorMessage = "O caminho do arquivo é obrigatório.")]
        public string CaminhoArquivo { get; set; }

        [Required(ErrorMessage = "O tipo é obrigatório.")]
        public string Tipo { get; set; }

        [Required(ErrorMessage = "O responsável é obrigatório.")]
        public string Responsavel { get; set; }
    }
}
