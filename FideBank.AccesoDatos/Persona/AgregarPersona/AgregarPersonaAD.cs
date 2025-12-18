using Fidebank.Abstracciones.AccesoADatos.Persona.AgregarPersona;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.Persona.AgregarPersona
{
    public class AgregarPersonaAD : IAgregarPersonaAD
    {
        private Contexto _elContexto;
        public AgregarPersonaAD()
        {
            _elContexto = new Contexto();
        }
        public async Task<int> Agregar(PersonaDto laPersonaParaGuardar)
        {
            int cantidadDeFilasAfectadas = 0;
            PersonaAD laPersonaEnEntidad = ConvierteObjetoAEntidad(laPersonaParaGuardar);
            _elContexto.Persona.Add(laPersonaEnEntidad);
            cantidadDeFilasAfectadas = await _elContexto.SaveChangesAsync();
            return cantidadDeFilasAfectadas;
        }
        private PersonaAD ConvierteObjetoAEntidad(PersonaDto laPersonaParaGuardar)
        {
            return new PersonaAD
            {
                IdentificacionPersona = laPersonaParaGuardar.IdentificacionPersona,
                TipoIdentificacion = laPersonaParaGuardar.TipoIdentificacion,
                NombrePersona = laPersonaParaGuardar.NombrePersona,
                PrimerApellidoPersona = laPersonaParaGuardar.PrimerApellidoPersona,
                SegundoApellidoPersona = laPersonaParaGuardar.SegundoApellidoPersona,
                Telefono = laPersonaParaGuardar.Telefono,
                CorreoElectronico = laPersonaParaGuardar.CorreoElectronico,
                Direccion = laPersonaParaGuardar.Direccion,
                EstadoDeRiesgo = laPersonaParaGuardar.EstadoDeRiesgo,
                FechaDeRegistro = laPersonaParaGuardar.FechaDeRegistro,
                FechaDeModificacion = laPersonaParaGuardar.FechaDeModificacion,
                Estado = laPersonaParaGuardar.Estado

            };
        }
    }
}
