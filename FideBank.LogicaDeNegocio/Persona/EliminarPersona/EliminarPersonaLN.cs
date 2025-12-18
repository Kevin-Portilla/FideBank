using Fidebank.Abstracciones.AccesoADatos.Persona.EliminarPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.General.GestionDeFechas;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.EliminarPersona;
using FideBank.AccesoDatos.Persona.EliminarPersona;
using FideBank.LogicaDeNegocio.General.GestionDeFechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.Persona.EliminarPersona
{
    public class EliminarPersonaLN : IEliminarPersonaLN
    {
        private readonly IEliminarPersonaAD _eliminarPersonaAD;
        private IFecha _fecha;

        public EliminarPersonaLN()
        {
            _eliminarPersonaAD = new EliminarPersonaAD();
            _fecha = new Fecha();
        }

        public int Eliminar(int idLaPersonaAEliminar)
        {
            int cantidadDeFilasAfectas = _eliminarPersonaAD.Eliminar(idLaPersonaAEliminar);
            return cantidadDeFilasAfectas;
        }
    }
}
