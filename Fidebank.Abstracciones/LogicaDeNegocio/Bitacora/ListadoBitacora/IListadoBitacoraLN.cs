using Fidebank.Abstracciones.ModelosParaUI.Bitacora;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.Bitacora.ListadoBitacora
{
    public interface IListadoBitacoraLN
    {
        List<BitacoraDto> Obtener();
    }
}
