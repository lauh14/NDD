using System.ComponentModel.DataAnnotations;

namespace MDD.Models
{
    public abstract class Entidade
    {
        [Required]
        [Display(Name = "Razão Social")]
        public string RazaoSocial { get; set; }

        [Required]
        public string CNPJ { get; set; }
    }

    public class Empresa : Entidade
    {
        [Required]
        public decimal ISS { get; set; }

        [Display(Name = "Ramo de Atuação")]
        [Required]
        public string RamoAtuacao { get; set; }
    }

    public class TerceiroSetor : Entidade
    {
        [Display(Name = "Nome da Entidade Social")]
        [Required]
        public string NomeEntidadeSocial { get; set; }
    }
}
