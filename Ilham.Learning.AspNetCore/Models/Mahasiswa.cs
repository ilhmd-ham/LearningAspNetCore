using System.ComponentModel.DataAnnotations;

namespace Ilham.Learning.AspNetCore.Models
{
    public class Mahasiswa
    {
        [Key] public int Id { get; set; }
        [Required(ErrorMessage = "Nama wajib diisi")]
        public required string Nama { get; set; }
        [Range(10, 100, ErrorMessage = "Umur harus antara 10 dan 100")]
        public int Umur { get; set; }
        [Required(ErrorMessage = "Jurusan wajib diisi")]
        public required string Jurusan { get; set; }
    }
}
