using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.PalabrasClaves.ObtenerPalabrasClavesPorId
{
    public interface IObtenerPalabrasClavesPorIdLN
    {
        PalabrasClavesDto Obtener(int idDeLaPalabraABuscar);
    }
}
