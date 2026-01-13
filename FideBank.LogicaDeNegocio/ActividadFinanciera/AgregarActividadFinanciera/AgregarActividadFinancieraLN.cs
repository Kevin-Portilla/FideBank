using Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera.AgregarActividadFinanciera;
using Fidebank.Abstracciones.AccesoADatos.Persona.AgregarPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.AgregarActividadFinanciera;
using Fidebank.Abstracciones.LogicaDeNegocio.General.GestionDeFechas;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.ActividadFinanciera.AgregarActividadFinanciera;
using FideBank.AccesoDatos.Persona.AgregarPersona;
using FideBank.LogicaDeNegocio.General.GestionDeFechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.ActividadFinanciera.AgregarActividadFinanciera
{
    public class AgregarActividadFinancieraLN : IAgregarActividadFinancieraLN
    {
        private IAgregarActividadFinancieraAD _agregarActividadFinaAD;
        private IFecha _fecha;
        public AgregarActividadFinancieraLN()
        {
            _agregarActividadFinaAD = new AgregarActividadFinancieraAD();
            _fecha = new Fecha();
        }

        public async Task<int> Agregar(ActividadFinancieraDto laActividadFinaParaGuardar)
        {
            laActividadFinaParaGuardar.FechaDeRegistro = _fecha.ObtenerFecha();
            laActividadFinaParaGuardar.FechaDeModificacion = null;
            laActividadFinaParaGuardar.Estado = true;
            int cantidadDeFilasAfectas = await _agregarActividadFinaAD.Agregar(laActividadFinaParaGuardar);
            return cantidadDeFilasAfectas;
        }
    }
}
