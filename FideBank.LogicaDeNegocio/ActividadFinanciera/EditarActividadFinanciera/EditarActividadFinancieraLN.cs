using Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera.EditarActividadFinanciera;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.EditarActividadFinanciera;
using Fidebank.Abstracciones.LogicaDeNegocio.General.GestionDeFechas;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using FideBank.AccesoDatos.ActividadFinanciera.EditarActividadFinanciera;
using FideBank.LogicaDeNegocio.General.GestionDeFechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.ActividadFinanciera.EditarActividadFinanciera
{
    public class EditarActividadFinancieraLN : IEditarActividadFinancieraLN
    {
        private IEditarActividadFinancieraAD _editarActividadFinaAD;
        private IFecha _fecha;

        public EditarActividadFinancieraLN()
        {
            _editarActividadFinaAD = new EditarActividadFinancieraAD();
            _fecha = new Fecha();
        }

        public int Editar(ActividadFinancieraDto laActividadFinaParaGuardar)
        {
            laActividadFinaParaGuardar.FechaDeModificacion = _fecha.ObtenerFecha();
            int cantidadDeFilasAfectas = _editarActividadFinaAD.Editar(laActividadFinaParaGuardar);
            return cantidadDeFilasAfectas;
        }
    }
}
