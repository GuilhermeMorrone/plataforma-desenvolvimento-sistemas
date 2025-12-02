using System;
using System.ComponentModel.DataAnnotations;

namespace P2plataformadessistemas.Models
{
    public class AlunoDTO
    {
        [Required]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public DateTime DataNascimento { get; set; }

        public bool Ativo { get; set; }
    }
}
