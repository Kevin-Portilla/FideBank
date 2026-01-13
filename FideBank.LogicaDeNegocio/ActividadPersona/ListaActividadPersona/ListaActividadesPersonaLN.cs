using Fidebank.Abstracciones.AccesoADatos.ActividadPersona.ListaActividadesPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadPersona.ListaActividadesPersona;
using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using FideBank.AccesoDatos.ActividadPersona.ListaActividadesPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.ActividadPersona.ListaActividadPersona
{
    public class ListaActividadesPersonaLN : IListaActividadesPersonaLN
    {
        private readonly IListaActividadesPersonaAD _listaActividadesPersonaAD;

        public ListaActividadesPersonaLN()
        {
            _listaActividadesPersonaAD = new ListaActividadesPersonaAD();
        }
        public List<ActividadPersonaDto> Obtener(int IdPersona)
        {
            List<ActividadPersonaDto> laListaDeActividadesPersona = _listaActividadesPersonaAD.Obtener(IdPersona);
            return laListaDeActividadesPersona;
        }
    }
}
