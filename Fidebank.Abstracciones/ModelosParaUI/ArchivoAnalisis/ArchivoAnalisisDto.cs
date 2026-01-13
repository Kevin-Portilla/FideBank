using Fidebank.Abstracciones.ModelosParaUI.Persona;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis
{
    public class ArchivoAnalisisDto
    {
        public int IdArchivo { get; set; }
        [Display(Name = "Nombre")]
        [Required]
        public string Nombre { get; set; }
        [Display(Name = "Texto del archivo")]
        [Required]
        public string TextoDelArchivo { get; set; }
        [Display(Name = "Fuente")]
        [Required]
        public string Fuente { get; set; }
        [Display(Name = "Fecha de registro")]
        [Required]
        public DateTime FechaDeRegistro { get; set; }

    }
}