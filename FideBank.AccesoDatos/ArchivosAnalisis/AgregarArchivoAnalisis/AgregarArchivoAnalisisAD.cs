using Fidebank.Abstracciones.AccesoADatos.ArchivosAnalisis;
using Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.ArchivosAnalisis.AgregarArchivoAnalisis
{
    public class AgregarArchivoAnalisisAD : IAgregarArchivoAnalisisAD
    {
        private Contexto _elContexto;
        public AgregarArchivoAnalisisAD()
        {
            _elContexto = new Contexto();
        }
        public async Task<int> Agregar(ArchivoAnalisisDto elArchivoAnalisisParaGuardar)
        {
            int cantidadDeFilasAfectadas = 0;
            ArchivoAnalisisAD elArchivoAnalisisEnEntidad = ConvierteObjetoAEntidad(elArchivoAnalisisParaGuardar);
            _elContexto.ArchivosDeAnalisi.Add(elArchivoAnalisisEnEntidad);
            cantidadDeFilasAfectadas = await _elContexto.SaveChangesAsync();
            return cantidadDeFilasAfectadas;
        }
        private ArchivoAnalisisAD ConvierteObjetoAEntidad(ArchivoAnalisisDto elArchivoAnalisisParaGuardar)
        {
            return new ArchivoAnalisisAD
            {
                IdArchivo = elArchivoAnalisisParaGuardar.IdArchivo,
                Nombre = elArchivoAnalisisParaGuardar.Nombre,
                TextoDelArchivo = elArchivoAnalisisParaGuardar.TextoDelArchivo,
                Fuente = elArchivoAnalisisParaGuardar.Fuente,
                FechaDeRegistro = elArchivoAnalisisParaGuardar.FechaDeRegistro

            };
        }
    }
}
