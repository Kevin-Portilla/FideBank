using Fidebank.Abstracciones.AccesoADatos.ArchivosAnalisis.ObtenerArchivoAnalisisPorId;
using Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.ArchivosAnalisis.ObtenerArchivoAnalisisPorID
{
    public class ObtenerArchivoAnalisisPorIDAD : IObtenerArchivoAnalisisPorIDAD
    {
        private Contexto _elContexto;
        public ObtenerArchivoAnalisisPorIDAD()
        {
            _elContexto = new Contexto();
        }
        public ArchivoAnalisisDto Obtener(int idDelArchivoAnalisisABuscar)
        {
            ArchivoAnalisisDto elArchivoAnalisisEnBaseDeDatos = (from archivoAnalisis in _elContexto.ArchivosDeAnalisi
                                                        where archivoAnalisis.IdArchivo == idDelArchivoAnalisisABuscar
                                                        select new ArchivoAnalisisDto
                                                        {
                                                            IdArchivo = archivoAnalisis.IdArchivo,
                                                            Nombre = archivoAnalisis.Nombre,
                                                            TextoDelArchivo = archivoAnalisis.TextoDelArchivo,
                                                            Fuente = archivoAnalisis.Fuente,
                                                            FechaDeRegistro = archivoAnalisis.FechaDeRegistro
                                                        }).FirstOrDefault();
            return elArchivoAnalisisEnBaseDeDatos;
        }
    }
}
