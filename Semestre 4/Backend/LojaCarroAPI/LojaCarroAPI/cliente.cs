using System.ComponentModel.DataAnnotations;

namespace LojaCarroAPI;

public class cliente
{
    public cliente(string nome, int idade, string objetivo, string cPF)
    {
        Nome = nome;
        Idade = idade;
        Objetivo = objetivo;
        CPF = cPF;
    }

    [Key]
    public Guid Id{ get; set; }

    public string Nome{ get; set; }

    public int Idade{ get; set; }

    [MaxLength]
    public string Objetivo{ get; set; }

    [StringLength(14)]
    public string CPF { get; set; }
}
