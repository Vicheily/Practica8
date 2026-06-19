using System.ComponentModel.DataAnnotations;

namespace Practica8.Models
{
    public class RefreshRequest
    {
        [Required]
        public string Token { get; set; } = string.Empty;
    }
}