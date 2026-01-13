using Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera.ObtenerActividadadFinancieraPorId;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ObtenerActividadadFinancieraPorId;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using FideBank.AccesoDatos.ActividadFinanciera.ObtenerActividadadFinancieraPorId;
using FideBank.AccesoDatos.ArchivosAnalisis.ObtenerArchivoAnalisisPorID;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.ActividadFinanciera.ObtenerActividadadFinancieraPorId
{
    public class ObtenerActividadadFinancieraPorIdLN : IObtenerActividadadFinancieraPorIdLN
    {
        private IObtenerActividadadFinancieraPorIdAD _obtenerActividadFinaPorIdAD;

        public ObtenerActividadadFinancieraPorIdLN()
        {
            _obtenerActividadFinaPorIdAD = new ObtenerActividadadFinancieraPorIdAD();
        }

        public ActividadFinancieraDto Obtener(int idDeLaActividadFinaABuscar)
        {
            ActividadFinancieraDto laActividadFinaEnBaseDeDatos = _obtenerActividadFinaPorIdAD.Obtener(idDeLaActividadFinaABuscar);
            return laActividadFinaEnBaseDeDatos;
        }
    }
}
