using System.ComponentModel.DataAnnotations;
namespace Veiculos.Models;

public class Naruto
{
    public Naruto() { }

    public Naruto(string nomePersonagem, string cla, string melhorJutsu, string vila, string rank, string chakraNature, string sensei,  int idade, string jutsuSecundario, string frase)
    {
        Id = Guid.NewGuid();
        NomePersonagem = nomePersonagem;
        Cla = cla;
        MelhorJutsu = melhorJutsu;
        Vila = vila;
        Rank = rank;
        ChakraNature = chakraNature;
        Sensei = sensei;
        Idade = idade;
        JutsuSecundario = jutsuSecundario;
        Frase = frase;
    }

    [Key] public Guid Id { get; set; }
    [StringLength(50)] public string NomePersonagem { get; set; }
    [StringLength(50)] public string Cla { get; set; }
    [StringLength(50)] public string MelhorJutsu { get; set; }
    [StringLength(50)] public string Vila { get; set; }          
    [StringLength(50)] public string Rank { get; set; }          
    [StringLength(50)] public string ChakraNature { get; set; }  
    [StringLength(50)] public string Sensei { get; set; }        
    public int Idade { get; set; }
    public bool Vivo { get; set; }
    [StringLength(50)] public string JutsuSecundario { get; set; }
    [StringLength(100)] public string Frase { get; set; }        
}