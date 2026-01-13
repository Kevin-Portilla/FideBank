using Fidebank.Abstracciones.ModelosParaUI.Bitacora;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.AccesoADatos.Bitacora.ListadoBitacora
{
    public interface IListadoBitacoraAD
    {
        List<BitacoraDto> Obtener();
    }
}
