using Fidebank.Abstracciones.AccesoADatos.PalabrasClaves.ObtenerPalabrasClavesPorId;
using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.PalabrasClaves.ObtenerPalabrasClavesPorId
{
    public class ObtenerPalabrasClavesPorIdAD : IObtenerPalabrasClavesPorIdAD
    {
        private Contexto _elContexto;
        public ObtenerPalabrasClavesPorIdAD()
        {
            _elContexto = new Contexto();
        }
        public PalabrasClavesDto Obtener(int idDeLaPalabraABuscar)
        {
            PalabrasClavesDto laPalabraEnBaseDeDatos = (from PalabrasClaves in _elContexto.PalabrasClave
                                                 where PalabrasClaves.IdPalabra == idDeLaPalabraABuscar
                                                        select new PalabrasClavesDto
                                                        {
                                                            IdPalabra = PalabrasClaves.IdPalabra,  
                                                            Palabra = PalabrasClaves.Palabra,
                                                            Orden = PalabrasClaves.Orden,
                                                            FechaDeRegistro = PalabrasClaves.FechaDeRegistro,
                                                            FechaDeModificacion = PalabrasClaves.FechaDeModificacion,
                                                            Estado = PalabrasClaves.Estado
                                                        }).FirstOrDefault();
            return laPalabraEnBaseDeDatos;
        }
    }
}
