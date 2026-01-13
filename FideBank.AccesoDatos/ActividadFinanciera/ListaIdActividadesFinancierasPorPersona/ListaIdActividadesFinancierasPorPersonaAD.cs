using Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera.ListaIdActividadesFinancierasPorPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.ActividadFinanciera.ListaIdActividadesFinancierasPorPersona
{
    public class ListaIdActividadesFinancierasPorPersonaAD : IListaIdActividadesFinancierasPorPersonaAD
    {
        private readonly Contexto _elContexto;

        public ListaIdActividadesFinancierasPorPersonaAD()
        {
            _elContexto = new Contexto(); 
        }

        public List<int> ObtenerIdsActividadesPorPersona(int IdPersona)
        {

            List<int> idsRegistrados = (from actividad in _elContexto.ActividadesPersona
                                        where actividad.IdPersona == IdPersona
                                        select actividad.IdActividadFinanciera) 
                                       .ToList();

            return idsRegistrados;
        }
    }
}
