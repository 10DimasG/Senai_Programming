using System.ComponentModel.DataAnnotations;

namespace LojaCarroAPI;

public class carro
{
    public carro(string modelo, int preco, int ano, int potencia)
    {
        Modelo = modelo;
        Preco = preco;
        Ano = ano;
        Potencia = potencia;
    }

    [Key]
    public Guid Id{ get; set; }


    [StringLength(100)]
    public string Modelo { get; set; }

    public int Preco{ get; set; }
    public int Ano{ get; set; }
    public int Potencia{ get; set; }
}

