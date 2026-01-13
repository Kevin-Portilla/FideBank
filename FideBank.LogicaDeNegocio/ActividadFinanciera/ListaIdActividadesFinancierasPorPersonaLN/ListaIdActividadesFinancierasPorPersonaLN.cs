using Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera.ListaIdActividadesFinancierasPorPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ListaIdActividadesFiancierasPorPersona;
using FideBank.AccesoDatos.ActividadFinanciera.ListaIdActividadesFinancierasPorPersona;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.ActividadFinanciera.ListaIdActividadesFinancierasPorPersonaLN
{
    public class ListaIdActividadesFinancierasPorPersonaLN : IListaIdActividadesFinancierasPorPersonaLN
    {
        private readonly IListaIdActividadesFinancierasPorPersonaAD _listaIdActividadesFinancierasPorPersonaAD;

        public ListaIdActividadesFinancierasPorPersonaLN()
        {
            _listaIdActividadesFinancierasPorPersonaAD = new ListaIdActividadesFinancierasPorPersonaAD();
        }

        public List<int> ObtenerIdsActividadesPorPersona(int IdPersona)
        {
            if (IdPersona <= 0)
            {
                throw new ArgumentException("El IdPersona debe ser un valor positivo.");
            }

            return _listaIdActividadesFinancierasPorPersonaAD.ObtenerIdsActividadesPorPersona(IdPersona);
        }
    }
}
