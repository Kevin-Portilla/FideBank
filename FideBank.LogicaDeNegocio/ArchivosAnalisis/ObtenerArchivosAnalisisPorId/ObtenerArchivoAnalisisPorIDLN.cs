using Fidebank.Abstracciones.AccesoADatos.ArchivosAnalisis.ObtenerArchivoAnalisisPorId;
using Fidebank.Abstracciones.AccesoADatos.Persona.ObtenerPersonaPorId;
using Fidebank.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivoAnalisisPorId;
using Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.ArchivosAnalisis.ObtenerArchivoAnalisisPorID;
using FideBank.AccesoDatos.Persona.ObtenerPersonaPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivosAnalisisPorId
{
    public class ObtenerArchivoAnalisisPorIDLN : IObtenerArchivoAnalisisPorIDLN
    {
        private IObtenerArchivoAnalisisPorIDAD _obtenerArchivoAnalisisPorIDAD;
        public ObtenerArchivoAnalisisPorIDLN()
        {
            _obtenerArchivoAnalisisPorIDAD = new ObtenerArchivoAnalisisPorIDAD();
        }

        public ArchivoAnalisisDto Obtener(int idDelArchivoAnalisisABuscar)
        {
            ArchivoAnalisisDto elArchivoAnalisisEnBaseDeDatos = _obtenerArchivoAnalisisPorIDAD.Obtener(idDelArchivoAnalisisABuscar);
            return elArchivoAnalisisEnBaseDeDatos;
        }

    }
}