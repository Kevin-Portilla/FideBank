using Fidebank.Abstracciones.ModelosParaUI.Persona;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.ModelosParaUI.AnalisisPersona
{
    public class AnalisisPersonaDto
    {

        public int IdAnalisis { get; set; }
        public int IdPersona { get; set; }
        [Display(Name = "Nivel de riesgo del análisis")]
        [Required]
        public int NivelDeRiesgoGenerado { get; set; }
        [Display(Name = "Cantidad de palabras clave")]
        [Required]
        public int TotalDePalabrasClaveEncontradas { get; set; }
        [Display(Name = "Cantidad de archivos")]
        [Required]
        public int CantidadDeArchivosEmparejados { get; set; }
        [Display(Name = "Fecha de análisis")]
        [Required]
        public DateTime FechaDeAnalisis { get; set; }
        [Display(Name = "Comentario")]
        [Required]
        public string Comentario { get; set; }
        public PersonaDto Persona { get; set; }

    }
}
