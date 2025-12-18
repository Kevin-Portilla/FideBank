using Fidebank.Abstracciones.AccesoADatos.Persona.ListaDePersonas;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.ListaDePersonas;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.Persona.ListaDePersonas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.Persona.ListaDePersonas
{
    public class ObtenerLaListaDePersonasLN : IObtenerListaDePersonasLN
    {
        private readonly IObtenerListaDePersonasAD _obtenerListaDePersonasAD;

        public ObtenerLaListaDePersonasLN()
        {
            _obtenerListaDePersonasAD = new ObtenerListaDePersonasAD();
        }
        public List<PersonaDto> Obtener()
        {
            List<PersonaDto> laListaDePersona = _obtenerListaDePersonasAD.Obtener();
            return laListaDePersona;
        }
    }
}
