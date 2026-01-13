using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves
{
    public class PalabrasClavesDto
    {
        public int IdPalabra { get; set; }
        [Display(Name = "Palabra")]
        [Required]
        public string Palabra { get; set; }
        [Display(Name = "Orden")]
        [Required]
        public int Orden { get; set; }
        [Display(Name = "Fecha de registro")]
        [Required]
        public DateTime FechaDeRegistro { get; set; }
        [Display(Name = "Fecha de modificación")]
        public DateTime? FechaDeModificacion { get; set; }
        [Display(Name = "Estado")]
        [Required]
        public bool Estado { get; set; }

    }
}
