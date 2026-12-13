using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AppFinal.Object
{
    [Table("Marcas")]
    public class MarcaClass
    {
        [Key]
        public int Id { get; private set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(255)]
        public string Descripcion { get; set; }

        [Column("Estado")]
        public bool Activo { get; set; }

        public MarcaClass(int id, string nombre, string descripcion, bool activo)
        {
            Id = id;
            Nombre = nombre;
            Descripcion = descripcion;
            Activo = activo;
        }
    }
}
