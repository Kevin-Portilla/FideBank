using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ObtenerActividadadFinancieraPorId
{
    public interface IObtenerActividadadFinancieraPorIdLN
    {
        ActividadFinancieraDto Obtener(int idDeLaActividadFinaABuscar);
    }
}
