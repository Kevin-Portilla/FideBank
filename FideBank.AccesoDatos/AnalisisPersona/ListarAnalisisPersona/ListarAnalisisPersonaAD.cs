using Fidebank.Abstracciones.AccesoADatos.AnalisisPersona.ListarAnalisisPersona;
using Fidebank.Abstracciones.ModelosParaUI.AnalisisPersona;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.AnalisisPersona.ListarAnalisisPersona
{
    public class ListarAnalisisPersonaAD : IListarAnalisisPersonaAD
    {
        private Contexto _elContexto;

        public ListarAnalisisPersonaAD()
        {
            _elContexto = new Contexto();
        }

        public List<AnalisisPersonaDto> Obtener()
        {
            List<AnalisisPersonaDto> laListaDeAnalisisPersona = (from analisispersona in _elContexto.AnalisisPersonas
                                                                 join persona in _elContexto.Persona
                                                                     on analisispersona.IdPersona equals persona.IdPersona
                                                                 group analisispersona by new
                                                                 {
                                                                     persona.IdPersona,
                                                                     persona.TipoIdentificacion,
                                                                     persona.NombrePersona,
                                                                     persona.PrimerApellidoPersona,
                                                                     persona.SegundoApellidoPersona,
                                                                     persona.EstadoDeRiesgo
                                                                 } into grupo
                                                                 let ultimoAnalisis = grupo.OrderByDescending(a => a.FechaDeAnalisis).FirstOrDefault()
                                                                 select new AnalisisPersonaDto
                                                                 {
                                                                     FechaDeAnalisis = ultimoAnalisis.FechaDeAnalisis,
                                                                     Persona = new PersonaDto
                                                                     {
                                                                         IdPersona = grupo.Key.IdPersona,
                                                                         TipoIdentificacion = grupo.Key.TipoIdentificacion,
                                                                         NombrePersona = grupo.Key.NombrePersona,
                                                                         PrimerApellidoPersona = grupo.Key.PrimerApellidoPersona,
                                                                         SegundoApellidoPersona = grupo.Key.SegundoApellidoPersona,
                                                                         EstadoDeRiesgo = grupo.Key.EstadoDeRiesgo
                                                                     }
                                                                 }).ToList();


            return laListaDeAnalisisPersona;
        }
    }
}
