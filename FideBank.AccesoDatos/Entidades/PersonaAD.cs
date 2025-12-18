using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.Entidades
{
    [Table("Personas")]
    public class PersonaAD
    {
        [Key]
        [Column("IdPersona")]
        public int IdPersona { get; set; }
        [Column("IdentificacionPersona")]
        public string IdentificacionPersona { get; set; }
        [Column("TipoIdentificacion")]
        public int TipoIdentificacion { get; set; }
        [Column("NombrePersona")]
        public string NombrePersona { get; set; }
        [Column("PrimerApellidoPersona")]
        public string PrimerApellidoPersona { get; set; }
        [Column("SegundoApellidoPersona")]
        public string SegundoApellidoPersona { get; set; }
        [Column("Telefono")]
        public string Telefono { get; set; }
        [Column("CorreoElectronico")]
        public string CorreoElectronico { get; set; }
        [Column("Direccion")]
        public string Direccion { get; set; }
        [Column("EstadoDeRiesgo")]
        public int EstadoDeRiesgo { get; set; }
        [Column("FechaDeRegistro")]
        public DateTime FechaDeRegistro { get; set; }
        [Column("FechaDeModificacion")]
        public DateTime? FechaDeModificacion { get; set; }
        [Column("Estado")]
        public bool Estado { get; set; }
        }
}
