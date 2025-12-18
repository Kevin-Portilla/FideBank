using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.ModelosParaUI.Persona
{
    public class PersonaDto
    {
        public int IdPersona { get; set; }
        [Display(Name = "Identificacion de Persona")]
        [Required]
        public string IdentificacionPersona { get; set; }
        [Required]
        public int TipoIdentificacion { get; set; }
        [Required]
        public string NombrePersona { get; set; }
        public string PrimerApellidoPersona { get; set; }
        public string SegundoApellidoPersona { get; set; }
        [Required]
        public string Telefono { get; set; }
        [Required]
        public string CorreoElectronico { get; set; }
        [Required]
        public string Direccion { get; set; }
        [Required]
        public int EstadoDeRiesgo { get; set; }
        public DateTime FechaDeRegistro { get; set; }
        public DateTime? FechaDeModificacion { get; set; }
        public bool Estado { get; set; }
    }
}