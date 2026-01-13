using Fidebank.Abstracciones.AccesoADatos.ActividadPersona.ObtenerActividadPersonaPorId;
using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.ActividadPersona.ObtenerActividadPersonaPorId
{
    public class ObtenerActividadPersonaPorIdAD : IObtenerActividadPersonaPorIdAD
    {
        private Contexto _elContexto;
        public ObtenerActividadPersonaPorIdAD()
        {
            _elContexto = new Contexto();
        }
        public ActividadPersonaDto Obtener(int idDeLaActividadPersonaABuscar)
        {
            ActividadPersonaDto laActividadPersonaEnBaseDeDatos = (from ActividadPersona in _elContexto.ActividadesPersona
                                                 where ActividadPersona.IdActividadPersona == idDeLaActividadPersonaABuscar
                                                 select new ActividadPersonaDto
                                                 {
                                                     IdActividadPersona = ActividadPersona.IdActividadPersona,
                                                     IdPersona = ActividadPersona.IdPersona,
                                                     Estado = ActividadPersona.Estado
                                                 }).FirstOrDefault();
            return laActividadPersonaEnBaseDeDatos;
        }
    }
}
