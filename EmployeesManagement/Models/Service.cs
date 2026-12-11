using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models
{
    public class Service
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Servico { get; set; } = string.Empty;
        [Range(1, 100000, ErrorMessage = "O valor da hora deve ser um valor positivo.")]
        public decimal ValorHora { get; set; }
        public bool ativo { get; set; } = false;

    }
}