using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.ActividadPersona.ObtenerActividadPersonaPorId
{
    public interface IObtenerActividadPersonaPorIdLN
    {
        ActividadPersonaDto Obtener(int idDeLaActividadPersonaABuscar);
    }
}
