using Fidebank.Abstracciones.AccesoADatos.AnalizarPersona;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using Fidebank.Abstracciones.ModelosParaUI.AnalisisPersona;
using Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis;
using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.Persona.AnalizarPersona
{
    public class AnalizarPersonaAD : IAnalizarPersonaAD
    {
        private Contexto _elContexto;
        public AnalizarPersonaAD()
        {
            _elContexto = new Contexto();
        }
        public AnalisisPersonaDto Analizar(PersonaDto persona,List<ArchivoAnalisisDto> archivosAnalisis,List<PalabrasClavesDto> listaPalabrasClave, List<ActividadFinancieraDto> listaActividadPersona)
        {
   
            List<ArchivoAnalisisDto> archivosFiltrados = new List<ArchivoAnalisisDto>();

            foreach (var archivo in archivosAnalisis)
            {
                if (string.IsNullOrEmpty(archivo.TextoDelArchivo))
                    continue;

                string texto = archivo.TextoDelArchivo.ToLower();

                if (persona.TipoIdentificacion == 1)
                {
                    if (texto.Contains(persona.IdentificacionPersona.ToLower()) ||
                        texto.Contains(persona.NombrePersona.ToLower()) ||
                        texto.Contains(persona.PrimerApellidoPersona.ToLower()) ||
                        texto.Contains(persona.SegundoApellidoPersona.ToLower()))
                    {
                        archivosFiltrados.Add(archivo);
                    }
                }
                else if (persona.TipoIdentificacion == 2)
                {
                    if (texto.Contains(persona.IdentificacionPersona.ToLower()) ||
                        texto.Contains(persona.NombrePersona.ToLower()))
                    {
                        archivosFiltrados.Add(archivo);
                    }
                }
            }

            if (archivosFiltrados.Count == 0)
            {             
                return new AnalisisPersonaDto
                {
                    IdPersona = persona.IdPersona,
                    NivelDeRiesgoGenerado = 0,
                    TotalDePalabrasClaveEncontradas = 0,
                    CantidadDeArchivosEmparejados = 0,
                    FechaDeAnalisis = DateTime.Now,
                    Comentario = "No se encontraron archivos relacionados con la persona."
                };
            }

            int totalPalabrasClaveEncontradas = 0;
            int cantidadArchivosEmparejados = archivosFiltrados.Count;

            foreach (var palabra in listaPalabrasClave)
            {
                int archivosCoincidentes = 0;
                foreach (var archivo in archivosFiltrados)
                {
                    if (archivo.TextoDelArchivo.IndexOf(palabra.Palabra, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        archivosCoincidentes++;
                    }
                }
                totalPalabrasClaveEncontradas += archivosCoincidentes;
            }

            int actividadesBajo = listaActividadPersona.Count(a => a.NivelDeRiesgo == 1);
            int actividadesMedio = listaActividadPersona.Count(a => a.NivelDeRiesgo == 2);
            int actividadesAlto = listaActividadPersona.Count(a => a.NivelDeRiesgo == 3);

            int nivelRiesgo = 0;
            string comentario = "";

 
            if ((actividadesBajo >= 1 && actividadesBajo <= 5 && totalPalabrasClaveEncontradas == 0) ||
                (cantidadArchivosEmparejados <= 4 && totalPalabrasClaveEncontradas == 0))
            {
                nivelRiesgo = 1;
                comentario = "La persona no es un riesgo crediticio para el banco.";
            }
            else if ((actividadesBajo > 5 || (actividadesMedio >= 1 && actividadesMedio <= 3)) ||
                     (cantidadArchivosEmparejados > 4 && cantidadArchivosEmparejados <= 5) ||
                     (totalPalabrasClaveEncontradas >= 1 && totalPalabrasClaveEncontradas <= 5))
            {
                nivelRiesgo = 2;
                comentario = "La persona se le puede brindar créditos con tope y tasa media.";
            }
            else if ((actividadesMedio > 4 || actividadesAlto == 1) ||
                     (cantidadArchivosEmparejados >= 5 && cantidadArchivosEmparejados <= 9) ||
                     (totalPalabrasClaveEncontradas > 5 && totalPalabrasClaveEncontradas <= 10))
            {
                nivelRiesgo = 3;
                comentario = "La persona no es apta para brindar créditos.";
            }
            else if ((actividadesAlto > 1) ||
                     (cantidadArchivosEmparejados > 10) ||
                     (totalPalabrasClaveEncontradas > 10))
            {
                nivelRiesgo = 4;
                comentario = "La persona queda bloqueada del sistema financiero.";
            }

            PersonaAD personaEnBase = _elContexto.Persona.FirstOrDefault(p => p.IdPersona == persona.IdPersona);
            if (personaEnBase != null)
            {
                personaEnBase.EstadoDeRiesgo = nivelRiesgo;
                personaEnBase.FechaDeModificacion = DateTime.Now;
            }
            _elContexto.SaveChanges();

            AnalisisPersonaDto analisisGenerado = new AnalisisPersonaDto
            {
                IdPersona = persona.IdPersona,
                NivelDeRiesgoGenerado = nivelRiesgo,
                TotalDePalabrasClaveEncontradas = totalPalabrasClaveEncontradas,
                CantidadDeArchivosEmparejados = cantidadArchivosEmparejados,
                FechaDeAnalisis = DateTime.Now,
                Comentario = comentario
            };

            return analisisGenerado;
        }



    }
}
