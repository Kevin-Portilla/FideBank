using Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera;
using Fidebank.Abstracciones.AccesoADatos.ActividadPersona.ListaActividadesPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ListaActividadesFinancieras;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using FideBank.AccesoDatos.ActividadFinanciera.ListaActividadesFinancieras;
using FideBank.AccesoDatos.ActividadPersona.ListaActividadesPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.ActividadFinanciera.ListaActividadesFinancieras
{
    public class ListaActividadesFinancierasLN : IListaActividadesFinancierasLN
    {
        private readonly IListaActividadesFinancierasAD _listaActividadesFinancierasAD;

        public ListaActividadesFinancierasLN()
        {
            _listaActividadesFinancierasAD = new ListaActividadesFinancierasAD();
        }
        public List<ActividadFinancieraDto> Obtener()
        {
            List<ActividadFinancieraDto> laListaDeActividadesFinancieras = _listaActividadesFinancierasAD.Obtener();
            return laListaDeActividadesFinancieras;
        }
    }
}
