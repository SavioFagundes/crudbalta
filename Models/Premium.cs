using System.ComponentModel.DataAnnotations;

namespace BaltaTest.Models
{
    public class Premium
    {
        [Display(Name = "Id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o título do Premium")]
        [StringLength(80, ErrorMessage = "O título deve conter até 80 caracteres")]
        [MinLength(5, ErrorMessage = "O título deve conter pelo menos 5 caracteres")]
        [Display(Name = "Título")]
        public string Title { get; set; } = string.Empty;

        [DataType(DataType.DateTime)]
        [Display(Name = "Início")]
        public DateTime StartDate { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Término")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Aluno")]
        [Required(ErrorMessage = "Aluno inválido")]
        public int StudentId { get; set; }

        public Student? Student { get; set; }
    }
}
