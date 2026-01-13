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
        [Display(Name = "Identificación")]
        [Required]
        public string IdentificacionPersona { get; set; }
        [Display(Name = "Tipo de identificación")]
        [Required]
        public int TipoIdentificacion { get; set; }
        [Display(Name = "Nombre")]
        [Required]
        public string NombrePersona { get; set; }
        [Display(Name = "Primer Apellido")]
        public string PrimerApellidoPersona { get; set; }
        [Display(Name = "Segundo Apellido")]
        public string SegundoApellidoPersona { get; set; }
        [Required]
        public string Telefono { get; set; }
        [Display(Name = "Correo Electronico")]
        [Required]
        public string CorreoElectronico { get; set; }
        [Required]
        public string Direccion { get; set; }
        [Display(Name = "Estado de riesgo")]
        [Required]
        public int EstadoDeRiesgo { get; set; }
        [Display(Name = "Fecha De Registro")]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "Fecha De Modificacion")]
        public DateTime? FechaDeModificacion { get; set; }
        [Display(Name = "Estado")]
        public bool Estado { get; set; }
    }
}