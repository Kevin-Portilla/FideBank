using Fidebank.Abstracciones.AccesoADatos.PalabrasClaves.ObtenerPalabrasClavesPorId;
using Fidebank.Abstracciones.AccesoADatos.PalabrasClaves.ObtenerPalabrasClavesPorPalabra;
using Fidebank.Abstracciones.LogicaDeNegocio.PalabrasClaves.ObtenerPalabrasClavesPorPalabra;
using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using FideBank.AccesoDatos.PalabrasClaves.ObtenerPalabrasClavesPorId;
using FideBank.AccesoDatos.PalabrasClaves.ObtenerPalabrasClavesPorPalabra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.PalabrasClaves.ObtenerPalabrasClavesPorPalabra
{
    public class ObtenerPalabrasClavesPorPalabraLN : IObtenerPalabrasClavesPorPalabraLN
    {
        private IObtenerPalabrasClavesPorPalabraAD _obtenerPalabraPorPalbraAD;

        public ObtenerPalabrasClavesPorPalabraLN()
        {
            _obtenerPalabraPorPalbraAD = new ObtenerPalabrasClavesPorPalabraAD();
        }

        public bool Obtener(string LaPalabraABuscar)
        {
            bool existe = _obtenerPalabraPorPalbraAD.Obtener(LaPalabraABuscar);
            return existe;
        }
    }
}
