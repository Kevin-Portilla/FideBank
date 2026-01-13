using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FideBank.UI.ViewModels.ActividadFinanciera
{
    public class ActividadFinancieraViewModel
    {
        public List<SelectListItem> ListaActividades { get; set; }

        public int IdActividadSeleccionada { get; set; }
        public int IdPersona { get; set; }
    }
}