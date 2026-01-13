using Fidebank.Abstracciones.AccesoADatos.ActividadPersona.ActualizarActividadPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadPersona.ActualizarActividadPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.General.GestionDeFechas;
using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using FideBank.AccesoDatos.ActividadPersona.EliminarActividadPersona;
using FideBank.LogicaDeNegocio.General.GestionDeFechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.ActividadPersona.ActualizarActividadPersona
{
    public class ActualizarActividadPersonaLN : IActualizarActividadPersonaLN
    {
        private readonly IActualizarActividadPersonaAD _actualizarActividadPersonaAD;
        private IFecha _fecha;

        public ActualizarActividadPersonaLN()
        {
            _actualizarActividadPersonaAD = new ActualizarActividadPersonaAD();
            _fecha = new Fecha();
        }

        public int ActualizarEstado(ActividadPersonaDto laActividadPersonaParaGuardar)
        {
            laActividadPersonaParaGuardar.FechaDeModificacion = _fecha.ObtenerFecha();

            if (laActividadPersonaParaGuardar.Estado == true)
            {
                laActividadPersonaParaGuardar.Estado = false;
            }
            else
            {
                laActividadPersonaParaGuardar.Estado = true;
            }

            int cantidadDeFilasAfectas = _actualizarActividadPersonaAD.ActualizarEstado(laActividadPersonaParaGuardar);
            return cantidadDeFilasAfectas;
        }
    }
}

