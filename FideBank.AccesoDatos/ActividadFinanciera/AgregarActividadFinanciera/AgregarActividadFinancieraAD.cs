using Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera.AgregarActividadFinanciera;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.ActividadFinanciera.AgregarActividadFinanciera
{
    public class AgregarActividadFinancieraAD : IAgregarActividadFinancieraAD
    {
        private Contexto _elContexto;
        public AgregarActividadFinancieraAD()
        {
            _elContexto = new Contexto();
        }
        public async Task<int> Agregar(ActividadFinancieraDto laActividadFinaParaGuardar)
        {
            int cantidadDeFilasAfectadas = 0;
            ActividadFinancieraAD laActividadFinaEnEntidad = ConvierteObjetoAEntidad(laActividadFinaParaGuardar);
            _elContexto.Actividades_Financiera.Add(laActividadFinaEnEntidad);
            cantidadDeFilasAfectadas = await _elContexto.SaveChangesAsync();
            return cantidadDeFilasAfectadas;
        }
        private ActividadFinancieraAD ConvierteObjetoAEntidad(ActividadFinancieraDto laActividadFinaParaGuardar)
        {
            return new ActividadFinancieraAD
            {
                IdActividadFinanciera = laActividadFinaParaGuardar.IdActividadFinanciera,
                NombreActividadFinanciera = laActividadFinaParaGuardar.NombreActividadFinanciera,
                DescripcionActividadFinanciera = laActividadFinaParaGuardar.DescripcionActividadFinanciera,
                NivelDeRiesgo = laActividadFinaParaGuardar.NivelDeRiesgo,
                FechaDeRegistro = laActividadFinaParaGuardar.FechaDeRegistro,
                FechaDeModificacion = laActividadFinaParaGuardar.FechaDeModificacion,
                Estado = laActividadFinaParaGuardar.Estado

            };
        }
    }
}
