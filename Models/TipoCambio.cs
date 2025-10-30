using System;
using System.ComponentModel.DataAnnotations;

namespace TipoCambioGT.Models
{
    public class TipoCambio
    {
        [Key]
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Moneda { get; set; }
        public decimal Venta { get; set; }
        public decimal Compra { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
