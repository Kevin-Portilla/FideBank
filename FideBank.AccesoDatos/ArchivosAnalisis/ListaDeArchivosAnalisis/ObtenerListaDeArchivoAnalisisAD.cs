using Fidebank.Abstracciones.AccesoADatos.ArchivosAnalisis.ListaDeArchivosAnalisis;
using Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.ArchivosAnalisis.ListaDeArchivosAnalisis
{
    public class ObtenerListaDeArchivoAnalisisAD : IObtenerListaDeArchivoAnalisisAD
    {
        private Contexto _elContexto;

        public ObtenerListaDeArchivoAnalisisAD()
        {
            _elContexto = new Contexto();
        }

        public List<ArchivoAnalisisDto> Obtener()
        {
            List<ArchivoAnalisisDto> laListaDeArchivosAnalisis = (from archivoAnalisis in _elContexto.ArchivosDeAnalisi
                                                 select new ArchivoAnalisisDto
                                                 {
                                                    IdArchivo = archivoAnalisis.IdArchivo,
                                                    Nombre = archivoAnalisis.Nombre,
                                                    TextoDelArchivo = archivoAnalisis.TextoDelArchivo,
                                                    Fuente = archivoAnalisis.Fuente,
                                                    FechaDeRegistro = archivoAnalisis.FechaDeRegistro
                                                 }).ToList();
            return laListaDeArchivosAnalisis;
        }
    }
}
