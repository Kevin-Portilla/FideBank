using Fidebank.Abstracciones.AccesoADatos.PalabrasClaves.ListaDePalabrasClaves;
using Fidebank.Abstracciones.LogicaDeNegocio.PalabrasClaves.ListaDePalabrasClaves;
using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using FideBank.AccesoDatos.PalabrasClaves.ListaDePalabrasClaves;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.PalabrasClaves.ListaDePalabrasClaves
{
    public class ListaDePalabrasClavesLN : IListaDePalabrasClavesLN
    {
        private IListaDePalabrasClavesAD _obtenerListaDePalabrasAD;

        public ListaDePalabrasClavesLN()
        {
            _obtenerListaDePalabrasAD = new ListaDePalabrasClavesAD();
        }
        public List<PalabrasClavesDto> Obtener()
        {
            List<PalabrasClavesDto> laListaDePalabras = _obtenerListaDePalabrasAD.Obtener();
            return laListaDePalabras;
        }
    }
}
