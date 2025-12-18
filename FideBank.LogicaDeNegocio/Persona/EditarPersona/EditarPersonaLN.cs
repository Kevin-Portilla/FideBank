using Fidebank.Abstracciones.AccesoADatos.Persona.EditarPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.General.GestionDeFechas;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.EditarPersona;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.Persona.EditarPersona;
using FideBank.LogicaDeNegocio.General.GestionDeFechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.Persona.EditarPersona
{
    public class EditarPersonaLN : IEditarPersonaLN
    {
        private readonly IEditarPersonaAD _editarPersonaAD;
        private IFecha _fecha;

        public EditarPersonaLN()
        {
            _editarPersonaAD = new EditarPersonaAD();
            _fecha = new Fecha();
        }

        public int Editar(PersonaDto laPersonaParaGuardar)
        {
            laPersonaParaGuardar.FechaDeModificacion = _fecha.ObtenerFecha();
            int cantidadDeFilasAfectas = _editarPersonaAD.Editar(laPersonaParaGuardar);
            return cantidadDeFilasAfectas;
        }
    }
}
