using Fidebank.Abstracciones.AccesoADatos.PalabrasClaves.ListaDePalabrasClaves;
using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.PalabrasClaves.ListaDePalabrasClaves
{
    public class ListaDePalabrasClavesAD : IListaDePalabrasClavesAD
    {
        private Contexto _elContexto;

        public ListaDePalabrasClavesAD()
        {
            _elContexto = new Contexto();
        }

        public List<PalabrasClavesDto> Obtener()
        {
            List<PalabrasClavesDto> laListaDePalabras = (from PalabrasClaves in _elContexto.PalabrasClave
                                                 select new PalabrasClavesDto
                                                 {
                                                    IdPalabra = PalabrasClaves.IdPalabra,
                                                    Palabra = PalabrasClaves.Palabra,
                                                    Orden = PalabrasClaves.Orden,
                                                    FechaDeRegistro = PalabrasClaves.FechaDeRegistro,
                                                    FechaDeModificacion = PalabrasClaves.FechaDeModificacion,
                                                    Estado = PalabrasClaves.Estado
                                                 }).ToList();
            return laListaDePalabras;
        }
    }
}
