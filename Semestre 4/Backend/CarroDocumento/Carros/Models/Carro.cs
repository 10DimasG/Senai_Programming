using System.ComponentModel.DataAnnotations;

namespace Veiculos.Models
{
    public class Carro
    {
        public Carro() { }

        public Carro(string marca, string modelo, int preco, int ano)
        {
            Id = Guid.NewGuid();
            Marca = marca;
            Modelo = modelo;
            Preco = preco;
            Ano = ano;
        }

        [Key] public Guid Id { get; set; }
        [StringLength(50)] public string Marca { get; set; }
        [StringLength(50)] public string Modelo { get; set; }
        public int Preco { get; set; }
        public int Ano { get; set; }
    }
}