using Fidebank.Abstracciones.AccesoADatos.PalabrasClaves.ObtenerPalabrasClavesPorId;
using Fidebank.Abstracciones.AccesoADatos.Persona.ObtenerPersonaPorId;
using Fidebank.Abstracciones.LogicaDeNegocio.PalabrasClaves.ObtenerPalabrasClavesPorId;
using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using FideBank.AccesoDatos.PalabrasClaves.ObtenerPalabrasClavesPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.PalabrasClaves.ObtenerPalabrasClavesPorId
{
    public  class ObtenerPalabrasClavesPorIdLN : IObtenerPalabrasClavesPorIdLN
    {
        private IObtenerPalabrasClavesPorIdAD _obtenerPalabraPorIdAD;

        public ObtenerPalabrasClavesPorIdLN()
        {
            _obtenerPalabraPorIdAD = new ObtenerPalabrasClavesPorIdAD();
        }

        public PalabrasClavesDto Obtener(int idDeLaPalabraABuscar)
        {
            PalabrasClavesDto laPalabraEnBaseDeDatos = _obtenerPalabraPorIdAD.Obtener(idDeLaPalabraABuscar);
            return laPalabraEnBaseDeDatos;
        }
    }
}
