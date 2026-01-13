using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera.ListaIdActividadesFinancierasPorPersona
{
    public interface IListaIdActividadesFinancierasPorPersonaAD
    {
        List<int> ObtenerIdsActividadesPorPersona(int IdPersona);
    }
}
