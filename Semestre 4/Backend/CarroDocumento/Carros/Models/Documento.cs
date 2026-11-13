using System.ComponentModel.DataAnnotations;

namespace Veiculos.Models
{
    public class Documento
    {
        public Documento(){ }

        public Documento(string nome, DateOnly data_Nascimento, string cpf)
        {
            Id = Guid.NewGuid();
            Nome = nome;
            Data_Nascimento = data_Nascimento;
            Cpf = cpf;
        }

        [Key]public Guid Id{ get; set; }

        [StringLength(50)]public string Nome{ get; set; }
        
        public DateOnly Data_Nascimento{ get; set; }

        [StringLength(11)]public string Cpf{ get; set; }

    }
}
