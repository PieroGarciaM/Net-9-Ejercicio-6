// Models/Producto.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductosApi.Models
{
    [Table("productos")]
    public class Producto
    {
        [Key]
        [Column("id_producto")]
        public int Id { get; set; }

        [Column("codigo"), MaxLength(10)]
        public string Codigo { get; set; }

        [Column("producto"), MaxLength(50)]
        public string Nombre { get; set; }

        [Column("descripcion"), MaxLength(300)]
        public string Descripcion { get; set; }

        [Column("presentacion"), MaxLength(50)]
        public string Presentacion { get; set; }

        [Column("precio_costo", TypeName = "decimal(8,2)")]
        public decimal PrecioCosto { get; set; }

        [Column("fecha_vencimiento", TypeName = "date")]
        public DateTime? FechaVencimiento { get; set; }
    }
}
