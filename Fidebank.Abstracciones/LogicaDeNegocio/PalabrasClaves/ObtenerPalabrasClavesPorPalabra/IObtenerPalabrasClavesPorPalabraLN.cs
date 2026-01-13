using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.PalabrasClaves.ObtenerPalabrasClavesPorPalabra
{
    public interface IObtenerPalabrasClavesPorPalabraLN
    {
        bool Obtener(string LaPalabraABuscar);
    }
}
