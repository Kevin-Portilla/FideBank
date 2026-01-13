using Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera.ObtenerActividadadFinancieraPorNombre;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.ActividadFinanciera.ObtenerActividadadFinancieraPorNombre
{
    public class ObtenerActividadadFinancieraPorNombreAD : IObtenerActividadadFinancieraPorNombreAD
    {
        private Contexto _elContexto;
        public ObtenerActividadadFinancieraPorNombreAD()
        {
            _elContexto = new Contexto();
        }
        public bool Obtener(string nombreDeLaActividadFinaABuscar)
        {
            ActividadFinancieraDto laActividadFinaEnBaseDeDatos = (from ActividadFinanciera in _elContexto.Actividades_Financiera
                                                                   where ActividadFinanciera.NombreActividadFinanciera == nombreDeLaActividadFinaABuscar
                                                                   select new ActividadFinancieraDto
                                                                   {
                                                                       IdActividadFinanciera = ActividadFinanciera.IdActividadFinanciera
                                                                   }).FirstOrDefault();
            if (laActividadFinaEnBaseDeDatos != null)
                return true;
            else
                return false;
        }
    }
}
