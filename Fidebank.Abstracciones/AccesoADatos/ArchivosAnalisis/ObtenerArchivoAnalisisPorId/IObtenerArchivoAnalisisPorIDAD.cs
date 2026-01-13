using Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.AccesoADatos.ArchivosAnalisis.ObtenerArchivoAnalisisPorId
{
    public interface IObtenerArchivoAnalisisPorIDAD
    {
        ArchivoAnalisisDto Obtener(int idDelArchivoAnalisisABuscar);
    }
}
