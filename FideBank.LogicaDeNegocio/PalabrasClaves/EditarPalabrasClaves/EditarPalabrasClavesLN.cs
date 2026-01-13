using Fidebank.Abstracciones.AccesoADatos.PalabrasClaves.EditarPalabrasClaves;
using Fidebank.Abstracciones.LogicaDeNegocio.General.GestionDeFechas;
using Fidebank.Abstracciones.LogicaDeNegocio.PalabrasClaves.EditarPalabrasClaves;
using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using FideBank.AccesoDatos.PalabrasClaves.EditarPalabrasClaves;
using FideBank.LogicaDeNegocio.General.GestionDeFechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.PalabrasClaves.EditarPalabrasClaves
{
    public class EditarPalabrasClavesLN : IEditarPalabrasClavesLN
    {
        private IEditarPalabrasClavesAD _editarPalabraAD;
        private IFecha _fecha;

        public EditarPalabrasClavesLN()
        {
            _editarPalabraAD = new EditarPalabrasClavesAD();
            _fecha = new Fecha();
        }

        public int Editar(PalabrasClavesDto laPalabraParaGuardar)
        {
            laPalabraParaGuardar.FechaDeModificacion = _fecha.ObtenerFecha();
            laPalabraParaGuardar.Estado = true;
            int cantidadDeFilasAfectas = _editarPalabraAD.Editar(laPalabraParaGuardar);
            return cantidadDeFilasAfectas;
        }
    }
}
