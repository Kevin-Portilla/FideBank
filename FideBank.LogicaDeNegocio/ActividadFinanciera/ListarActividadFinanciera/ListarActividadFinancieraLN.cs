using Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera.ListarActividadFinanciera;
using Fidebank.Abstracciones.AccesoADatos.Persona.ListaDePersonas;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ListarActividadFinanciera;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.ActividadFinanciera.ListarActividadFinanciera;
using FideBank.AccesoDatos.Persona.ListaDePersonas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.ActividadFinanciera.ListarActividadFinanciera
{
    public class ListarActividadFinancieraLN : IListarActividadFinancieraLN
    {
        private IListarActividadFinancieraAD _obtenerListaDeActividadesFinaAD;

        public ListarActividadFinancieraLN()
        {
            _obtenerListaDeActividadesFinaAD = new ListarActividadFinancieraAD();
        }
        public List<ActividadFinancieraDto> Obtener()
        {
            List<ActividadFinancieraDto> laListaDeActividadFina = _obtenerListaDeActividadesFinaAD.Obtener();
            return laListaDeActividadFina;
        }
    }
}
