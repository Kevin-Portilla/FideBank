using Fidebank.Abstracciones.AccesoADatos.PalabrasClaves.AgregarPalabrasClaves;
using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.PalabrasClaves
{
    public class AgregarPalabrasClavesAD : IAgregarPalabrasClavesAD
    {
        private Contexto _elContexto;
        public AgregarPalabrasClavesAD()
        {
            _elContexto = new Contexto();
        }
        public async Task<int> Agregar(PalabrasClavesDto laPalabraParaGuardar)
        {
            int cantidadDeFilasAfectadas = 0;
            PalabrasClavesAD laPalabraEnEntidad = ConvierteObjetoAEntidad(laPalabraParaGuardar);
            _elContexto.PalabrasClave.Add(laPalabraEnEntidad);
            cantidadDeFilasAfectadas = await _elContexto.SaveChangesAsync();
            return cantidadDeFilasAfectadas;
        }
        private PalabrasClavesAD ConvierteObjetoAEntidad(PalabrasClavesDto laPalabraParaGuardar)
        {
            return new PalabrasClavesAD
            {
                IdPalabra = laPalabraParaGuardar.IdPalabra,
                Palabra = laPalabraParaGuardar.Palabra,
                Orden = laPalabraParaGuardar.Orden,
                FechaDeRegistro = laPalabraParaGuardar.FechaDeRegistro,
                FechaDeModificacion = laPalabraParaGuardar.FechaDeModificacion,
                Estado = laPalabraParaGuardar.Estado

            };
        }
    }
}
