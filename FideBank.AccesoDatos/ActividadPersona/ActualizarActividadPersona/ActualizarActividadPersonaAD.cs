using Fidebank.Abstracciones.AccesoADatos.ActividadPersona.ActualizarActividadPersona;
using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.ActividadPersona.EliminarActividadPersona
{
    public class ActualizarActividadPersonaAD : IActualizarActividadPersonaAD

    {

        private readonly Contexto _elContexto;

        public ActualizarActividadPersonaAD()
        {
            _elContexto = new Contexto();
        }

        public int ActualizarEstado(ActividadPersonaDto laActividadPersonaParaGuardar)
        {
            int cantidadDeFilasAfectadas = 0;
            ActividadPersonaAD laACtividadPersonaEnBaseDeDatos = _elContexto.ActividadesPersona
                .Where(actividadPersonaABuscar =>
                actividadPersonaABuscar.IdActividadPersona == laActividadPersonaParaGuardar.IdActividadPersona).FirstOrDefault();
            if (laACtividadPersonaEnBaseDeDatos != null)
            {

                laACtividadPersonaEnBaseDeDatos.Estado = laActividadPersonaParaGuardar.Estado;
                cantidadDeFilasAfectadas = _elContexto.SaveChanges();
            }
            return cantidadDeFilasAfectadas;
        }
    }
}
