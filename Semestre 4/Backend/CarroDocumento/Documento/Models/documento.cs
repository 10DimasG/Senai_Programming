using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;

namespace Documento.Models
{
    public class documento
    {
        public documento(){ }

        public documento(string nome, DateOnly dataNascimento, string cpf)
        {
            id = Guid.NewGuid();
            Nome = nome;
            DataNascimento = dataNascimento;
            Cpf = cpf;
        }

        [Key]public Guid id{ get; set; }
        
        [StringLength(50)] public string Nome{ get; set; }

        public DateOnly DataNascimento{ get; set; }

        [StringLength(11)]public string Cpf{ get; set; }

    }
}
