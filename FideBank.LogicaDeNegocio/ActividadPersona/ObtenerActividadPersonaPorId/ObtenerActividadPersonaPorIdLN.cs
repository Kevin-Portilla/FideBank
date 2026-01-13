using Fidebank.Abstracciones.AccesoADatos.ActividadPersona.ObtenerActividadPersonaPorId;
using Fidebank.Abstracciones.AccesoADatos.Persona.ObtenerPersonaPorId;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadPersona.ObtenerActividadPersonaPorId;
using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.ActividadPersona.ObtenerActividadPersonaPorId;
using FideBank.AccesoDatos.Persona.ObtenerPersonaPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.ActividadPersona.ObtenerActividadPersonaPorId
{
    public class ObtenerActividadPersonaPorIdLN : IObtenerActividadPersonaPorIdLN
    {
        private readonly IObtenerActividadPersonaPorIdAD _obtenerActividadPersonaPorIdAD;

        public ObtenerActividadPersonaPorIdLN()
        {
            _obtenerActividadPersonaPorIdAD = new ObtenerActividadPersonaPorIdAD();
        }

        public ActividadPersonaDto Obtener(int idDeLaActividadPersonaABuscar)
        {
            ActividadPersonaDto laActividadPersonaEnBaseDeDatos = _obtenerActividadPersonaPorIdAD.Obtener(idDeLaActividadPersonaABuscar);
            return laActividadPersonaEnBaseDeDatos;
        }
    }
}
