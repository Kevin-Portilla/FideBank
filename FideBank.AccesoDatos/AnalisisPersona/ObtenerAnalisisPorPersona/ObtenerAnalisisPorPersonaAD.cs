using Fidebank.Abstracciones.AccesoADatos.AnalisisPersona.ObtenerAnalisisPorPersona;
using Fidebank.Abstracciones.ModelosParaUI.AnalisisPersona;
using Fidebank.Abstracciones.ModelosParaUI.Bitacora;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.AnalisisPersona.ObtenerAnalisisPorPersona
{
    public class ObtenerAnalisisPorPersonaAD : IObtenerAnalisisPorPersonaAD
    {
        private Contexto _elContexto;
        public ObtenerAnalisisPorPersonaAD()
        {
            _elContexto = new Contexto();
        }
        public List<AnalisisPersonaDto> Obtener(int idDelPersonaABuscar)
        {
            List<AnalisisPersonaDto> laListaDeAnalisisPersona = (from analisispersona in _elContexto.AnalisisPersonas
                                                                 where analisispersona.IdPersona == idDelPersonaABuscar
                                                                 orderby analisispersona.FechaDeAnalisis descending
                                                                 select new AnalisisPersonaDto
                                                                 {
                                                                     NivelDeRiesgoGenerado = analisispersona.NivelDeRiesgoGenerado,
                                                                     TotalDePalabrasClaveEncontradas = analisispersona.TotalDePalabrasClaveEncontradas,
                                                                     CantidadDeArchivosEmparejados = analisispersona.CantidadDeArchivosEmparejados,
                                                                     FechaDeAnalisis = analisispersona.FechaDeAnalisis,
                                                                     Comentario = analisispersona.Comentario
                                                                 }).ToList();
            return laListaDeAnalisisPersona;
        }
    }
}
