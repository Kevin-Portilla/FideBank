using Fidebank.Abstracciones.AccesoADatos.Bitacora.ListadoBitacora;
using Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis;
using Fidebank.Abstracciones.ModelosParaUI.Bitacora;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.Bitacora.ListadoBitacora
{
    public class ListadoBitacoraAD : IListadoBitacoraAD
    {
        private Contexto _elContexto;

        public ListadoBitacoraAD()
        {
            _elContexto = new Contexto();
        }

        public List<BitacoraDto> Obtener()
        {
            List<BitacoraDto> laListaDeBitacora = (from Bitacoras in _elContexto.Bitacoras
                                                   orderby Bitacoras.FechaDeEvento descending
                                                   select new BitacoraDto
                                                                  {
                                                                    
                                                                      IdEvento = Bitacoras.IdEvento,
                                                                      TablaDeEvento = Bitacoras.TablaDeEvento,
                                                                      TipoDeEvento = Bitacoras.TipoDeEvento,
                                                                      FechaDeEvento = Bitacoras.FechaDeEvento,
                                                                      DescripcionDeEvento = Bitacoras.DescripcionDeEvento,
                                                                      StackTrace = Bitacoras.StackTrace,
                                                                      DatosAnteriores = Bitacoras.DatosAnteriores,
                                                                      DatosPosteriores = Bitacoras.DatosPosteriores

                                                                  }).ToList();
            return laListaDeBitacora;
        }
    }
}
