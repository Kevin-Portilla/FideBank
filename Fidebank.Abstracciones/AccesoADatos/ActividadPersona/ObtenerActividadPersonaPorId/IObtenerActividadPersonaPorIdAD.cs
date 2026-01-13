using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.AccesoADatos.ActividadPersona.ObtenerActividadPersonaPorId
{
    public interface IObtenerActividadPersonaPorIdAD
    {
        ActividadPersonaDto Obtener(int idDeLaActividadPersonaABuscar);
    }
}
