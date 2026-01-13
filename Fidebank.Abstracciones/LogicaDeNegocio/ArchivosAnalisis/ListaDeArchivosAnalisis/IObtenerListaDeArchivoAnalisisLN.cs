using Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.ListaDeArchivosAnalisis
{
    public interface IObtenerListaDeArchivoAnalisisLN
    {
        List<ArchivoAnalisisDto> Obtener();
    }
}
