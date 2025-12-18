using Fidebank.Abstracciones.AccesoADatos.Persona.ObtenerPersonaPorId;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.ObtenerPersonaPorId;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.Persona.ObtenerPersonaPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.Persona.ObtenerPersonaPorId
{
    public class ObtenerPersonaPorIdLN : IObtenerPersonaPorIdLN
    {
        private readonly IObtenerPersonaPorIdAD _obtenerPersonaPorIdAD;

        public ObtenerPersonaPorIdLN()
        {
            _obtenerPersonaPorIdAD = new ObtenerPersonaPorIdAD();
        }

        public PersonaDto Obtener(int idDeLaPersonaABuscar)
        {
            PersonaDto laPersonaEnBaseDeDatos = _obtenerPersonaPorIdAD.Obtener(idDeLaPersonaABuscar);
            return laPersonaEnBaseDeDatos;
        }
    }
}
