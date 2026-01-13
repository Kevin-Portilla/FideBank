using Fidebank.Abstracciones.AccesoADatos.Persona.ObtenerPersonaPorId;
using Fidebank.Abstracciones.AccesoADatos.Persona.ObtenerPersonaPorIdentificacion;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.ObtenerPersonaPorIdentificacion;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.Persona.ObtenerPersonaPorId;
using FideBank.AccesoDatos.Persona.ObtenerPersonaPorIdentificacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.Persona.ObtenerPersonaPorIdentificacion
{
    public class ObtenerPersonaPorIdentificacionLN : IObtenerPersonaPorIdentificacionLN
    {
        private IObtenerPersonaPorIdentificacionAD _obtenerPersonaPorIdendificacionAD;

        public ObtenerPersonaPorIdentificacionLN()
        {
            _obtenerPersonaPorIdendificacionAD = new ObtenerPersonaPorIdentificacionAD();
        }

        public bool Obtener(string identificacionDeLaPersonaABuscar)
        {
            bool existe = _obtenerPersonaPorIdendificacionAD.Obtener(identificacionDeLaPersonaABuscar);
            return existe;
        }
    }
}
