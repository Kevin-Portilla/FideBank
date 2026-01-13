using Fidebank.Abstracciones.AccesoADatos.Persona.AgregarPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.General.GestionDeFechas;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.AgregarPersona;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.Persona.AgregarPersona;
using FideBank.LogicaDeNegocio.General.GestionDeFechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.Persona.AgregarPersona
{
    public class AgregarPersonaLN : IAgregarPersonaLN
    {
        private IAgregarPersonaAD _agregarPersonaAD;
        private IFecha _fecha;
        public AgregarPersonaLN()
        {
            _agregarPersonaAD = new AgregarPersonaAD();
            _fecha = new Fecha();
        }

        public async Task<int> Agregar(PersonaDto laPersonaParaGuardar)
        {
            laPersonaParaGuardar.FechaDeRegistro = _fecha.ObtenerFecha();
            laPersonaParaGuardar.FechaDeModificacion = null;
            laPersonaParaGuardar.Estado = true;
            laPersonaParaGuardar.EstadoDeRiesgo = 0;
            int cantidadDeFilasAfectas = await _agregarPersonaAD.Agregar(laPersonaParaGuardar);
            return cantidadDeFilasAfectas;
        }
    }
}
