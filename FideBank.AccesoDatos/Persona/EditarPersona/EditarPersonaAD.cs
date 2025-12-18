using Fidebank.Abstracciones.AccesoADatos.Persona.EditarPersona;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.Persona.EditarPersona
{
    public class EditarPersonaAD : IEditarPersonaAD
    {
        private Contexto _elContexto;
        public EditarPersonaAD()
        {
            _elContexto = new Contexto();
        }

        public int Editar(PersonaDto laPersonaParaGuardar)
        {
            int cantidadDeFilasAfectadas = 0;
            PersonaAD laPersonaEnBaseDeDatos = _elContexto.Persona
                .Where(personaABuscar =>
                personaABuscar.IdPersona == laPersonaParaGuardar.IdPersona).FirstOrDefault();
            if (laPersonaEnBaseDeDatos != null)
            {
                laPersonaEnBaseDeDatos.NombrePersona = laPersonaParaGuardar.NombrePersona;
                laPersonaEnBaseDeDatos.PrimerApellidoPersona = laPersonaParaGuardar.PrimerApellidoPersona;
                laPersonaEnBaseDeDatos.SegundoApellidoPersona = laPersonaParaGuardar.SegundoApellidoPersona;
                laPersonaEnBaseDeDatos.Telefono = laPersonaParaGuardar.Telefono;
                laPersonaEnBaseDeDatos.CorreoElectronico = laPersonaParaGuardar.CorreoElectronico;
                laPersonaEnBaseDeDatos.Direccion = laPersonaParaGuardar.Direccion;
                laPersonaEnBaseDeDatos.FechaDeModificacion = laPersonaParaGuardar.FechaDeModificacion;
                laPersonaEnBaseDeDatos.Estado = laPersonaParaGuardar.Estado;
                cantidadDeFilasAfectadas = _elContexto.SaveChanges();
            }
            return cantidadDeFilasAfectadas;
        }
    }
}
