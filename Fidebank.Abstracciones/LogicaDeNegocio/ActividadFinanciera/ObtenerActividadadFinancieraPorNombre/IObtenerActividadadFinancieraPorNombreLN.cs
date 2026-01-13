using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ObtenerActividadadFinancieraPorNombre
{
    public interface IObtenerActividadadFinancieraPorNombreLN
    {
        bool Obtener(string nombreDeLaActividadFinaABuscar);
    }
}
