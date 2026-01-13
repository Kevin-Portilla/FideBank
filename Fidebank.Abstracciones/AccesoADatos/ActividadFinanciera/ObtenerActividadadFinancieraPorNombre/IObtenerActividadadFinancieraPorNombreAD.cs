using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera.ObtenerActividadadFinancieraPorNombre
{
    public interface IObtenerActividadadFinancieraPorNombreAD
    {
        bool Obtener(string nombreDeLaActividadFinaABuscar);
    }
}
