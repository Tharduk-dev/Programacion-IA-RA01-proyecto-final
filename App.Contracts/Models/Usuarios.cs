
using System.ComponentModel.DataAnnotations;

namespace App.Models.Models
{
    public class Usuarios
    {
        public int Id { get; set; }
        [MaxLength(100)]
        public string Name { get; set; }
        [MaxLength(100)]
        public string Password { get; set; }
        [MaxLength(20)]
        public string StorageType { get; set; }
    }
}
