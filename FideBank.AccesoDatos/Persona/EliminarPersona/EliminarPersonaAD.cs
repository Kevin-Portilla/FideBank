using Fidebank.Abstracciones.AccesoADatos.Persona.EliminarPersona;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.Persona.EliminarPersona
{
    public class EliminarPersonaAD : IEliminarPersonaAD
    {
        private Contexto _elContexto;
        public EliminarPersonaAD()
        {
            _elContexto = new Contexto();
        }
        public int Eliminar(int idLaPersonaAEliminar)
        {
            int cantidadDeFilasAfectadas = 0;
            PersonaAD laPersonaEnBaseDeDatos = _elContexto.Persona
                .Where(personaABuscar =>
                personaABuscar.IdPersona == idLaPersonaAEliminar).FirstOrDefault();
            if (laPersonaEnBaseDeDatos != null)
            {
                _elContexto.Persona.Remove(laPersonaEnBaseDeDatos);
                cantidadDeFilasAfectadas = _elContexto.SaveChanges();
            }
            return cantidadDeFilasAfectadas;
        }
    }
}
