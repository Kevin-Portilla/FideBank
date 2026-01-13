using Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera.ObtenerActividadadFinancieraPorId;
using Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera.ObtenerActividadadFinancieraPorNombre;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ObtenerActividadadFinancieraPorNombre;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using FideBank.AccesoDatos.ActividadFinanciera.ObtenerActividadadFinancieraPorId;
using FideBank.AccesoDatos.ActividadFinanciera.ObtenerActividadadFinancieraPorNombre;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.ActividadFinanciera.ObtenerActividadadFinancieraPorNombre
{
    public class ObtenerActividadadFinancieraPorNombreLN : IObtenerActividadadFinancieraPorNombreLN
    {
        private IObtenerActividadadFinancieraPorNombreAD _obtenerActividadFinaPorNombreAD;

        public ObtenerActividadadFinancieraPorNombreLN()
        {
            _obtenerActividadFinaPorNombreAD = new ObtenerActividadadFinancieraPorNombreAD();
        }

        public bool Obtener(string nombreDeLaActividadFinaABuscar)
        {
            bool existe = _obtenerActividadFinaPorNombreAD.Obtener(nombreDeLaActividadFinaABuscar);
            return existe;
        }
    }
}
