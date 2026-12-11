using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models
{
    public class Function
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "O Cargo é obrigatório.")]
        public string Cargo { get; set; } = string.Empty;
        public bool ativo { get; set; } = false;
    }
}