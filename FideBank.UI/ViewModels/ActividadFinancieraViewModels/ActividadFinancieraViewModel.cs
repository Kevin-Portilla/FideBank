using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FideBank.UI.ViewModels.ActividadFinancieraViewModels
{
    public class ActividadFinancieraViewModel
    {
        public List<System.Web.Mvc.SelectListItem> ListaActividades { get; set; }
        public int IdActividadSeleccionada { get; set; }
    }
}