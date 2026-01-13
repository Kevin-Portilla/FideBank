using Fidebank.Abstracciones.AccesoADatos.ActividadPersona.AgregarActividadPersona;
using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.ActividadPersona.AgregarActividadPersona
{
    public class AgregarActividadPersonaAD : IAgregarActividadPersonaAD
    {
        private Contexto _elContexto;
        public AgregarActividadPersonaAD()
        {
            _elContexto = new Contexto();
        }
        public async Task<int> Agregar(ActividadPersonaDto laActividadParaGuardar)
        {
            int cantidadDeFilasAfectadas = 0;
            ActividadPersonaAD laActividadEnEntidad = ConvierteObjetoAEntidad(laActividadParaGuardar);
            _elContexto.ActividadesPersona.Add(laActividadEnEntidad);
            cantidadDeFilasAfectadas = await _elContexto.SaveChangesAsync();
            return cantidadDeFilasAfectadas;
        }
        private ActividadPersonaAD ConvierteObjetoAEntidad(ActividadPersonaDto laActividadParaGuardar)
        {
            return new ActividadPersonaAD
            {
                IdActividadPersona = laActividadParaGuardar.IdActividadPersona,
                IdActividadFinanciera = laActividadParaGuardar.IdActividadFinanciera,
                IdPersona = laActividadParaGuardar.IdPersona,
                FechaDeRegistro = laActividadParaGuardar.FechaDeRegistro,
                FechaDeModificacion = laActividadParaGuardar.FechaDeModificacion,
                Estado = true
            };
        }
    }
}
