using Fidebank.Abstracciones.AccesoADatos.Bitacora;
using Fidebank.Abstracciones.ModelosParaUI.Bitacora;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.Bitacora
{
    public class AgregarBitacoraAD : IAgregarBitacoraAD
    {
        private Contexto _elContexto;
        public AgregarBitacoraAD()
        {
            _elContexto = new Contexto();
        }
        public async Task<int> Agregar(BitacoraDto laBitacoraParaGuardar)
        {
            int cantidadDeFilasAfectadas = 0;
            BitacoraAD laBitacoraEnEntidad = ConvierteObjetoAEntidad(laBitacoraParaGuardar);
            _elContexto.Bitacoras.Add(laBitacoraEnEntidad);
            cantidadDeFilasAfectadas = await _elContexto.SaveChangesAsync();
            return cantidadDeFilasAfectadas;
        }
        private BitacoraAD ConvierteObjetoAEntidad(BitacoraDto laBitacoraParaGuardar)
        {
            return new BitacoraAD
            {
                IdEvento = laBitacoraParaGuardar.IdEvento,
                TablaDeEvento = laBitacoraParaGuardar.TablaDeEvento,
                TipoDeEvento = laBitacoraParaGuardar.TipoDeEvento,
                FechaDeEvento = laBitacoraParaGuardar.FechaDeEvento,
                DescripcionDeEvento = laBitacoraParaGuardar.DescripcionDeEvento,
                StackTrace = laBitacoraParaGuardar.StackTrace,
                DatosAnteriores = laBitacoraParaGuardar.DatosAnteriores,
                DatosPosteriores = laBitacoraParaGuardar.DatosPosteriores
            };
        }
    }
}
