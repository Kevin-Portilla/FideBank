using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.Entidades
{
    [Table("PalabrasClaves")]
    public class PalabrasClavesAD
    {
        [Key]
        [Column("IdPalabra")]
        public int IdPalabra { get; set; }
        [Column("Palabra")]
        public string Palabra { get; set; }
        [Column("Orden")]
        public int Orden { get; set; }
        [Column("FechaDeRegistro")]
        public DateTime FechaDeRegistro { get; set; }
        [Column("FechaDeModificacion")]
        public DateTime? FechaDeModificacion { get; set; }
        [Column("Estado")]
        public bool Estado { get; set; }
    }
}
