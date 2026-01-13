using Fidebank.Abstracciones.AccesoADatos.Persona.ObtenerPersonaPorIdentificacion;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.Persona.ObtenerPersonaPorIdentificacion
{
    public class ObtenerPersonaPorIdentificacionAD : IObtenerPersonaPorIdentificacionAD
    {
        private Contexto _elContexto;
        public ObtenerPersonaPorIdentificacionAD()
        {
            _elContexto = new Contexto();
        }
        public bool Obtener(string identificacionDeLaPersonaABuscar)
        {
            PersonaDto laPersonaEnBaseDeDatos = (from Personas in _elContexto.Persona
                                                 where Personas.IdentificacionPersona == identificacionDeLaPersonaABuscar
                                                 select new PersonaDto
                                                 {
                                                     IdPersona = Personas.IdPersona
                                                 }).FirstOrDefault();

            if (laPersonaEnBaseDeDatos != null)
                return true;
            else
                return false;

        }

    }
}
