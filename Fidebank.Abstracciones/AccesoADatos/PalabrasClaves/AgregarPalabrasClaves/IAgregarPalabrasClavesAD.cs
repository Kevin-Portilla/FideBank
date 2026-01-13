using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.AccesoADatos.PalabrasClaves.AgregarPalabrasClaves
{
    public interface IAgregarPalabrasClavesAD
    {
        Task<int> Agregar(PalabrasClavesDto laPalabraParaGuardar);
    }
}
