using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LeccionSaul.Models
{
    [Table("Gatos")]
    public class Gatos
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; } // EF lo configura como Identity automáticamente

        [Required]
        [Column("Nombre")]
        [MaxLength(50)]
        public string Nombre { get; set; }

        [Required]
        [Column("Raza")]
        [MaxLength(50)]
        public string Raza { get; set; }
        [Required]
        [Column("Edad")]
        public int Edad { get; set; }
        [Required]
        [Column("Peso")]
        public decimal Peso { get; set; }

        [Required]
        [Column("fechaNacimiento")]
        public DateTime FechaNacimiento { get; set; }
        [Required]
        [Column("EstaVacunado")]
        public bool EstaVacunado { get; set; }

        [Required]
        [Column("Color")]
        public string Color { get; set; }

        public Gatos(int id, string nombre, string raza, int edad, decimal peso, DateTime fechaNacimiento, bool estaVacunado, string color)
        {
            Id = id;
            Nombre = nombre;
            Raza = raza;
            Edad = edad;
            Peso = peso;
            FechaNacimiento = fechaNacimiento;
            EstaVacunado = estaVacunado;
            Color = color;
        }

        public void Imprimir()
        {
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Raza: {Raza}");
            Console.WriteLine($"Edad: {Edad}");
            Console.WriteLine($"Peso: {Peso}");
            Console.WriteLine($"FechaNacimiento: {FechaNacimiento}");
            Console.WriteLine($"EstaVacunado: {EstaVacunado}");
            Console.WriteLine($"Color: {Color}");
        }
    }
}
