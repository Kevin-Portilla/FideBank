using Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera.ListaIdActividadesFinancierasPorPersona;
using Fidebank.Abstracciones.AccesoADatos.ActividadPersona.AgregarActividadPersona;
using Fidebank.Abstracciones.AccesoADatos.Persona.AgregarPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ListaIdActividadesFiancierasPorPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ListarActividadFinanciera;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadPersona.AgregarActividadPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.General.GestionDeFechas;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.AccesoDatos.ActividadFinanciera.ListaIdActividadesFinancierasPorPersona;
using FideBank.AccesoDatos.ActividadPersona.AgregarActividadPersona;
using FideBank.AccesoDatos.Persona.AgregarPersona;
using FideBank.LogicaDeNegocio.ActividadFinanciera.ListaIdActividadesFinancierasPorPersonaLN;
using FideBank.LogicaDeNegocio.ActividadFinanciera.ListarActividadFinanciera;
using FideBank.LogicaDeNegocio.General.GestionDeFechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.ActividadPersona.AgregarActividadPersona
{
    public class AgregarActividadPersonaLN : IAgregarActividadPersonaLN
    {
        private IAgregarActividadPersonaAD _agregarActividadPersonaAD;
        
        private IFecha _fecha;
        public AgregarActividadPersonaLN()
        {
            _agregarActividadPersonaAD = new AgregarActividadPersonaAD();
            _fecha = new Fecha();
        }

        public async Task<int> Agregar(ActividadPersonaDto laActividadParaGuardar)
        {
            laActividadParaGuardar.FechaDeRegistro = _fecha.ObtenerFecha();
            laActividadParaGuardar.FechaDeModificacion = null;
            int cantidadDeFilasAfectas = await _agregarActividadPersonaAD.Agregar(laActividadParaGuardar);
            return cantidadDeFilasAfectas;
        }
    }
}
