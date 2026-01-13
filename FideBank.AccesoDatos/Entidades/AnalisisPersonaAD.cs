using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.Entidades
{
    [Table("Analisis_Persona")]
    public class AnalisisPersonaAD
    {
        [Key]
        [Column("IdAnalisis")]
        public int IdAnalisis { get; set; }
        [Column("IdPersona")]
        public int IdPersona { get; set; }
        [Column("NivelDeRiesgoGenerado")]
        public int NivelDeRiesgoGenerado { get; set; }
        [Column("TotalDePalabrasClaveEncontradas")]
        public int TotalDePalabrasClaveEncontradas { get; set; }
        [Column("CantidadDeArchivosEmparejados")]
        public int CantidadDeArchivosEmparejados { get; set; }
        [Column("FechaDeAnalisis")]
        public DateTime FechaDeAnalisis { get; set; }
        [Column("Comentario")]
        public string Comentario { get; set; }
    }
}
