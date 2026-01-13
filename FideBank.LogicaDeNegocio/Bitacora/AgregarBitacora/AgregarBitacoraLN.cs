
using Fidebank.Abstracciones.AccesoADatos.Bitacora;
using Fidebank.Abstracciones.LogicaDeNegocio.Bitacora.AgregarBitacora;
using Fidebank.Abstracciones.LogicaDeNegocio.General.GestionDeFechas;
using Fidebank.Abstracciones.ModelosParaUI.Bitacora;
using FideBank.AccesoDatos.Bitacora;
using FideBank.LogicaDeNegocio.General.GestionDeFechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.Bitacora.AgregarBitacora
{
    public class AgregarBitacoraLN : IAgregarBitacoraLN
    {
        private IAgregarBitacoraAD _agregarBitacoraAD;
        private IFecha _fecha;

        public AgregarBitacoraLN()
        {
            _agregarBitacoraAD = new AgregarBitacoraAD();
            _fecha = new Fecha();
        }

        public async Task<int> Agregar(BitacoraDto laBitacoraParaGuardar)
        {
            laBitacoraParaGuardar.FechaDeEvento = _fecha.ObtenerFecha();
            int cantidadDeFilasAfectas = await _agregarBitacoraAD.Agregar(laBitacoraParaGuardar);
            return cantidadDeFilasAfectas;
        }
    }
}
