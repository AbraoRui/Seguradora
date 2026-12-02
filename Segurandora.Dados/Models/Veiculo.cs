using System.ComponentModel.DataAnnotations;

namespace Seguradora.Dados.Models
{
    public class Veiculo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string Placa { get; set; }

        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Ano { get; set; }
        public string Cor { get; set; }
        public bool Ativo { get; set; }
    }
}