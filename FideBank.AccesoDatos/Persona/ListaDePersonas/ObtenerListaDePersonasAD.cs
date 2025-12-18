using Fidebank.Abstracciones.AccesoADatos.Persona.ListaDePersonas;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.Persona.ListaDePersonas
{
    public class ObtenerListaDePersonasAD : IObtenerListaDePersonasAD
    {
        private Contexto _elContexto;

        public ObtenerListaDePersonasAD()
        {
            _elContexto = new Contexto();
        }

        public List<PersonaDto> Obtener()
        {
            List<PersonaDto> laListaDePersona = (from Personas in _elContexto.Persona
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
                                                       }).ToList();
            return laListaDePersona;
        }
    }
}
