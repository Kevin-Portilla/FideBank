using Fidebank.Abstracciones.AccesoADatos.PalabrasClaves.ObtenerPalabrasClavesPorPalabra;
using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.PalabrasClaves.ObtenerPalabrasClavesPorPalabra
{
    public class ObtenerPalabrasClavesPorPalabraAD : IObtenerPalabrasClavesPorPalabraAD
    {
        private Contexto _elContexto;
        public ObtenerPalabrasClavesPorPalabraAD()
        {
            _elContexto = new Contexto();
        }
        public bool Obtener(string PalabraABuscar)
        {
            string palabraEnMayusculas = PalabraABuscar.ToUpper();

            PalabrasClavesDto laPalabraEnBaseDeDatos = (from PalabrasClaves in _elContexto.PalabrasClave
                                                        where PalabrasClaves.Palabra.ToUpper() == palabraEnMayusculas
                                                        select new PalabrasClavesDto
                                                        {
                                                            IdPalabra = PalabrasClaves.IdPalabra
                                                        }).FirstOrDefault();
            if (laPalabraEnBaseDeDatos != null)
                return true;
            else
                return false;
        }
    }
}
