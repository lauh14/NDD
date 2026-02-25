using System.ComponentModel.DataAnnotations;

namespace MDD.Models
{
    public abstract class Documento
    {
        [Required]
        [Display(Name = "Nome do Arquivo")]
        public string NomeArquivo { get; set; }

        [Required]
        public string Caminho { get; set; }

        [Display(Name = "Data de Criação")]
        public DateTime DataCriacao { get; set; }

        [Required]
        [Display(Name = "Tipo de Documento")]
        public string TipoDocumento { get; set; }

        [Required]
        public string Responsavel { get; set; }
    }

    public class DocumentoTemporario : Documento
    {
        [Display(Name = "Tempo de Armazenamento (meses)")]
        [Required]
        public int TempoArmazenamento { get; set; }
    }

    public class DocumentoDefinitivo : Documento
    {
        [Display(Name = "Tipo de Arquivo")]
        [Required]
        public string TipoArquivo { get; set; }
    }
}
