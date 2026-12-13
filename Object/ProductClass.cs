using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AppFinal.Object
{
    [Table("Productos")]
    public class ProductClass
    {
        [Key]
        [Column("ID")]
        public int Id { get; private set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; }

        [Required]
        [StringLength(100)]
        public string Categoria { get; set; }

        [Required]
        [StringLength(100)]
        public string Marca { get; set; }

        public ProductClass(int id, string nombre, string marca, string categoria, decimal precio)
        {
            Id = id;
            Nombre = nombre;
            Marca = marca;
            Categoria = categoria;
            Precio = precio;
        }
        public override string ToString()
        {
            return $"{Id} | {Nombre} | {Marca} | {Categoria} | {Precio:0.00}";
        }
  
    }
}
