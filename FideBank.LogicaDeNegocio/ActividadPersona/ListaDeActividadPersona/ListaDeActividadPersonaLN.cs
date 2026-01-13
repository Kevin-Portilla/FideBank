using Fidebank.Abstracciones.AccesoADatos.ActividadPersona.ListaActividadesPersona;
using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using FideBank.AccesoDatos.ActividadPersona.ListaActividadesPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.ActividadPersona.ListaActividadPersona
{
    public class ListaDeActividadPersonaLN : IListaDeActividadPersonaLN
    {
        private IListaDeActividadPersonaAD _listaDeActividadPersonaAD;

        public ListaDeActividadPersonaLN()
        {
            _listaDeActividadPersonaAD = new ListaDeActividadPersonaAD();
        }
        public List<ActividadPersonaDto> Obtener(int IdPersona)
        {
            List<ActividadPersonaDto> laListaDeActividadesPersona = _listaDeActividadPersonaAD.Obtener(IdPersona);
            return laListaDeActividadesPersona;
        }
    }
}
