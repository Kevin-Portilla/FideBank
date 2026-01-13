using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera
{
    public class ActividadFinancieraDto
    {
        public int IdActividadFinanciera { get; set; }
        [Display(Name = "Actividad financiera")]
        [Required]
        public string NombreActividadFinanciera { get; set; }
        [Display(Name = "Descripción")]
        [Required]
        public string DescripcionActividadFinanciera { get; set; }
        [Display(Name = "Nivel de riesgo")]
        [Required]
        public int NivelDeRiesgo { get; set; }
        [Display(Name = "Fecha de registro")]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "Fecha de modificacion")]
        public DateTime? FechaDeModificacion { get; set; }
        [Display(Name = "Estado")]
        [Required]
        public bool Estado { get; set; }
    }
}