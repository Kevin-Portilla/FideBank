using Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera.ObtenerActividadadFinancieraPorId;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.ActividadFinanciera.ObtenerActividadadFinancieraPorId
{
    public class ObtenerActividadadFinancieraPorIdAD : IObtenerActividadadFinancieraPorIdAD
    {
        private Contexto _elContexto;
        public ObtenerActividadadFinancieraPorIdAD()
        {
            _elContexto = new Contexto();
        }
        public ActividadFinancieraDto Obtener(int idDeLaActividadFinaABuscar)
        {
            ActividadFinancieraDto laActividadFinaEnBaseDeDatos = (from ActividadFinanciera in _elContexto.Actividades_Financiera
                                                 where ActividadFinanciera.IdActividadFinanciera == idDeLaActividadFinaABuscar
                                                   select new ActividadFinancieraDto
                                                   {
                                                        IdActividadFinanciera = ActividadFinanciera.IdActividadFinanciera,
                                                        NombreActividadFinanciera = ActividadFinanciera.NombreActividadFinanciera,
                                                        DescripcionActividadFinanciera = ActividadFinanciera.DescripcionActividadFinanciera,
                                                        NivelDeRiesgo = ActividadFinanciera.NivelDeRiesgo,
                                                        FechaDeRegistro = ActividadFinanciera.FechaDeRegistro,
                                                        FechaDeModificacion = ActividadFinanciera.FechaDeModificacion,
                                                        Estado = ActividadFinanciera.Estado
                                                   }).FirstOrDefault();
            return laActividadFinaEnBaseDeDatos;
        }
    }
}
