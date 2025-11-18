using System.ComponentModel.DataAnnotations;

namespace MvcNdd.Models
{
    public class DocumentoDefinitivo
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

        [Required(ErrorMessage = "O tempo de armazenamento é obrigatório.")]
        [Range(1, 100, ErrorMessage = "O tempo de armazenamento deve ser entre 1 e 100 anos.")]
        public int TempoArmazenamento { get; set; }
    }
}
