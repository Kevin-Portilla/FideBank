using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.AccesoADatos.PalabrasClaves.EditarPalabrasClaves
{
    public interface IEditarPalabrasClavesAD
    {
        int Editar(PalabrasClavesDto laPalabraParaGuardar);
    }
}
