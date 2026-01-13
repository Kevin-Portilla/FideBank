using Fidebank.Abstracciones.AccesoADatos.AnalisisPersona.AgregarAnalisisPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.AnalisisPersona.AgregarAnalisisPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.General.GestionDeFechas;
using Fidebank.Abstracciones.ModelosParaUI.AnalisisPersona;
using FideBank.AccesoDatos.AnalisisPersona.AgregarAnalisisPersona;
using FideBank.LogicaDeNegocio.General.GestionDeFechas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.AnalisisPersona.AgregarAnalisisPersona
{
    public class AgregarAnalisisPersonaLN : IAgregarAnalisisPersonaLN
    {
        private IAgregarAnalisisPersonaAD _agregarAnalisisPersonaAD;
        private IFecha _fecha;

        public AgregarAnalisisPersonaLN()
        {
            _agregarAnalisisPersonaAD = new AgregarAnalisisPersonaAD();
            _fecha = new Fecha();
        }

        public async Task<int> Agregar(AnalisisPersonaDto elAnalisisPersonaParaGuardar)
        {
            elAnalisisPersonaParaGuardar.FechaDeAnalisis = _fecha.ObtenerFecha();
            int cantidadDeFilasAfectas = await _agregarAnalisisPersonaAD.Agregar(elAnalisisPersonaParaGuardar);
            return cantidadDeFilasAfectas;
        }

        }
}
