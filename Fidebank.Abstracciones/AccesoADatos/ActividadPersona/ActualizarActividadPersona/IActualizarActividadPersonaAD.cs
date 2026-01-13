using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.AccesoADatos.ActividadPersona.ActualizarActividadPersona
{
    public interface IActualizarActividadPersonaAD
    {
        int ActualizarEstado(ActividadPersonaDto laActividadPersonaParaGuardar);
    }
}
