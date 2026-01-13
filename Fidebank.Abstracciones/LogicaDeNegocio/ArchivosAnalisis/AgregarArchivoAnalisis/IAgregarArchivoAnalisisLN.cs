using Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.AgregarArchivoAnalisis
{
    public interface IAgregarArchivoAnalisisLN
    {
        Task<int> Agregar(ArchivoAnalisisDto elArchivoAnalisisParaGuardar);
    }
}
