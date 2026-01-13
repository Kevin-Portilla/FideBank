using Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivoAnalisisPorId
{
    public interface IObtenerArchivoAnalisisPorIDLN
    {
        ArchivoAnalisisDto Obtener(int idDelArchivoAnalisisABuscar);
    }
}
