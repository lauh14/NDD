using System.ComponentModel.DataAnnotations;

namespace MDD.Models
{
    public abstract class Usuario
    {
        [Key] public int id { get; set; }
        [Required] public string nome { get; set; }
        [Required, EmailAddress] public string email { get; set; }
        [Required, DataType(DataType.Password)] public string senha { get; set; }
    }

    public class Cliente : Usuario
    {
       [Required, DataType(DataType.Date), Display(Name = "Data de Nascimento")]
       public DateTime DataNascimento { get; set; }

       [Required(ErrorMessage = "Por favor selecione um dos planos")]
       [Display(Name = "Plano de pagamento")] public string PlanoPagamento { get; set; }
    }

    public class Gestor : Usuario
    {
        public string Empresa{ get; set; }
        public string Cargo { get; set; }
    }
}
