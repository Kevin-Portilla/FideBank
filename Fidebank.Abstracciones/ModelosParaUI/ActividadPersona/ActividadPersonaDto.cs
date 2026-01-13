using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.ModelosParaUI.ActividadPersona
{
    public class ActividadPersonaDto
    {
        public int IdActividadPersona { get; set; }
        public int IdActividadFinanciera { get; set; }
        public int IdPersona { get; set; }
        public DateTime FechaDeRegistro { get; set; }
        public DateTime? FechaDeModificacion { get; set; }
        public bool Estado { get; set; }

        [Display(Name = "Estado")]
        public string EstadoEnProsa
        {
            get
            {
                return this.Estado ? "Activo" : "Inactivo";
            }
        }

        [Display(Name = "Actividad financiera")]
        public string ActividadFinanciera { get; set; }
        public int NivelDeRiesgo { get; set; }

        [Display(Name = "Nivel de riesgo")]
        public string NiveldeRiesgoEnProsa
        {
            get
            {
                int nivelNumerico = this.NivelDeRiesgo;

                switch (nivelNumerico)
                {
                    case 0:
                        return "Sin analisis";
                    case 1:
                        return "Bajo";
                    case 2:
                        return "Medio";
                    case 3:
                        return "Alto";
                    case 4:
                        return "Crítico";
                    default:
                        return "Sin analisis";
                }
            }
        }

        [Display(Name = "Fecha de registro")]
        public DateTime FechaDeRegistroActividadFinanciera { get; set; }

    }
}