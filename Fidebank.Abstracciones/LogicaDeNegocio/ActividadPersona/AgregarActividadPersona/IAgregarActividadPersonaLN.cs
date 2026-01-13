using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.ActividadPersona.AgregarActividadPersona
{
    public interface IAgregarActividadPersonaLN
    {
        Task<int> Agregar(ActividadPersonaDto laActividadParaGuardar);
    }
}
