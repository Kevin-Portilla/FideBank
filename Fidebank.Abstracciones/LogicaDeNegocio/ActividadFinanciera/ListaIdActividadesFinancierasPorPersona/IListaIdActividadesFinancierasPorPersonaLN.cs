using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ListaIdActividadesFiancierasPorPersona
{
    public interface IListaIdActividadesFinancierasPorPersonaLN
    {
        List<int> ObtenerIdsActividadesPorPersona(int IdPersona);
    }
}
