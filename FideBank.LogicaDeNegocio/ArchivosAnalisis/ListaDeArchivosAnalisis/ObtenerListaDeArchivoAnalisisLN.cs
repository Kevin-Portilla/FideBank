using Fidebank.Abstracciones.AccesoADatos.ArchivosAnalisis.ListaDeArchivosAnalisis;
using Fidebank.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.ListaDeArchivosAnalisis;
using Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis;
using FideBank.AccesoDatos.ArchivosAnalisis.ListaDeArchivosAnalisis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.ArchivosAnalisis.ListaDeArchivosAnalisis
{
    public class ObtenerListaDeArchivoAnalisisLN : IObtenerListaDeArchivoAnalisisLN
    {
        private IObtenerListaDeArchivoAnalisisAD _obtenerListaDeArchivoAnalisisAD;
        public ObtenerListaDeArchivoAnalisisLN()
        {
            _obtenerListaDeArchivoAnalisisAD = new ObtenerListaDeArchivoAnalisisAD();
        }
        public List<ArchivoAnalisisDto> Obtener()
        {
            List<ArchivoAnalisisDto> laListaDeArchivoAnalisis = _obtenerListaDeArchivoAnalisisAD.Obtener();
            return laListaDeArchivoAnalisis;
        }
    }
}
