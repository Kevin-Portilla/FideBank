using Fidebank.Abstracciones.AccesoADatos.ArchivosAnalisis;
using Fidebank.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.AgregarArchivoAnalisis;
using Fidebank.Abstracciones.LogicaDeNegocio.General.GestionDeFechas;
using Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.ArchivosAnalisis.AgregarArchivoAnalisis;
using FideBank.LogicaDeNegocio.General.GestionDeFechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.ArchivosAnalisis.AgregarArchivoAnalisis
{
    public class AgregarArchivoAnalisisLN : IAgregarArchivoAnalisisLN
    {
        private IAgregarArchivoAnalisisAD _agregarArchivoAnalisisAD;
        private IFecha _fecha;

        public AgregarArchivoAnalisisLN()
        {
            _agregarArchivoAnalisisAD = new AgregarArchivoAnalisisAD();
            _fecha = new Fecha();
        }

        public async Task<int> Agregar(ArchivoAnalisisDto elArchivoAnalisisParaGuardar)
        {
            elArchivoAnalisisParaGuardar.FechaDeRegistro = _fecha.ObtenerFecha();
            int cantidadDeFilasAfectas = await _agregarArchivoAnalisisAD.Agregar(elArchivoAnalisisParaGuardar);
            return cantidadDeFilasAfectas;
        }
    }
}
