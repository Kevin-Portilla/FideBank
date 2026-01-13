using Fidebank.Abstracciones.AccesoADatos.PalabrasClaves.AgregarPalabrasClaves;
using Fidebank.Abstracciones.LogicaDeNegocio.General.GestionDeFechas;
using Fidebank.Abstracciones.LogicaDeNegocio.PalabrasClaves.AgregarPalabrasClaves;
using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using FideBank.AccesoDatos.PalabrasClaves;
using FideBank.LogicaDeNegocio.General.GestionDeFechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.PalabrasClaves.AgregarPalabrasClaves
{
    public class AgregarPalabrasClavesLN : IAgregarPalabrasClavesLN
    {
        private IAgregarPalabrasClavesAD _agregarPalabraAD;
        private IFecha _fecha;
        public AgregarPalabrasClavesLN()
        {
            _agregarPalabraAD = new AgregarPalabrasClavesAD();
            _fecha = new Fecha();
        }

        public async Task<int> Agregar(PalabrasClavesDto laPalabraParaGuardar)
        {
            laPalabraParaGuardar.FechaDeRegistro = _fecha.ObtenerFecha();
            laPalabraParaGuardar.FechaDeModificacion = null;
            laPalabraParaGuardar.Estado = true;
            int cantidadDeFilasAfectas = await _agregarPalabraAD.Agregar(laPalabraParaGuardar);
            return cantidadDeFilasAfectas;
        }
    }
}
