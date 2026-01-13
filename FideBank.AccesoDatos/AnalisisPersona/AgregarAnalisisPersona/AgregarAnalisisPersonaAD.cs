using Fidebank.Abstracciones.AccesoADatos.AnalisisPersona.AgregarAnalisisPersona;
using Fidebank.Abstracciones.ModelosParaUI.AnalisisPersona;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.AnalisisPersona.AgregarAnalisisPersona
{
    public class AgregarAnalisisPersonaAD : IAgregarAnalisisPersonaAD
    {
        private Contexto _elContexto;
        public AgregarAnalisisPersonaAD()
        {
            _elContexto = new Contexto();
        }

        public async Task<int> Agregar(AnalisisPersonaDto elAnalisisPersonaParaGuardar)
        {
            int cantidadDeFilasAfectadas = 0;
            AnalisisPersonaAD elAnalisisPersonaEnEntidad = ConvierteObjetoAEntidad(elAnalisisPersonaParaGuardar);
            _elContexto.AnalisisPersonas.Add(elAnalisisPersonaEnEntidad);
            cantidadDeFilasAfectadas = await _elContexto.SaveChangesAsync();
            return cantidadDeFilasAfectadas;
        }

        private AnalisisPersonaAD ConvierteObjetoAEntidad(AnalisisPersonaDto elAnalisisPersonaParaGuardar)
        {
            return new AnalisisPersonaAD
            {
                IdAnalisis = elAnalisisPersonaParaGuardar.IdAnalisis,
                IdPersona = elAnalisisPersonaParaGuardar.IdPersona,
                NivelDeRiesgoGenerado = elAnalisisPersonaParaGuardar.NivelDeRiesgoGenerado,
                TotalDePalabrasClaveEncontradas = elAnalisisPersonaParaGuardar.TotalDePalabrasClaveEncontradas,
                CantidadDeArchivosEmparejados = elAnalisisPersonaParaGuardar.CantidadDeArchivosEmparejados,
                FechaDeAnalisis = elAnalisisPersonaParaGuardar.FechaDeAnalisis,
                Comentario = elAnalisisPersonaParaGuardar.Comentario
            };
        }

    }
}
