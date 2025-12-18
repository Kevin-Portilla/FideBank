using Fidebank.Abstracciones.AccesoADatos.Persona.ObtenerPersonaPorId;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.Persona.ObtenerPersonaPorId
{
    public class ObtenerPersonaPorIdAD : IObtenerPersonaPorIdAD
    {
        private Contexto _elContexto;
        public ObtenerPersonaPorIdAD()
        {
            _elContexto = new Contexto();
        }
        public PersonaDto Obtener(int idDeLaPersonaABuscar)
        {
            PersonaDto laPersonaEnBaseDeDatos = (from Personas in _elContexto.Persona
                                                     where Personas.IdPersona == idDeLaPersonaABuscar
                                                  select new PersonaDto
                                                  {
                                                      IdPersona = Personas.IdPersona,
                                                      IdentificacionPersona = Personas.IdentificacionPersona,
                                                      TipoIdentificacion = Personas.TipoIdentificacion,
                                                      NombrePersona = Personas.NombrePersona,
                                                      PrimerApellidoPersona = Personas.PrimerApellidoPersona,
                                                      SegundoApellidoPersona = Personas.SegundoApellidoPersona,
                                                      Telefono = Personas.Telefono,
                                                      CorreoElectronico = Personas.CorreoElectronico,
                                                      Direccion = Personas.Direccion,
                                                      EstadoDeRiesgo = Personas.EstadoDeRiesgo,
                                                      FechaDeRegistro = Personas.FechaDeRegistro,
                                                      FechaDeModificacion = Personas.FechaDeModificacion,
                                                      Estado = Personas.Estado
                                                  }).FirstOrDefault();
            return laPersonaEnBaseDeDatos;
        }
    }
}
