using Fidebank.Abstracciones.AccesoADatos.AnalisisPersona.ObtenerAnalisisPorPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.AnalisisPersona.ObtenerAnalisisPorPersona;
using Fidebank.Abstracciones.ModelosParaUI.AnalisisPersona;
using FideBank.AccesoDatos.AnalisisPersona.ObtenerAnalisisPorPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.AnalisisPersona.ObtenerAnalisisPorPersona
{
    public class ObtenerAnalisisPorPersonaLN : IObtenerAnalisisPorPersonaLN
    {
        private IObtenerAnalisisPorPersonaAD _obtenerAnalisisPorPersonaAD;

        public ObtenerAnalisisPorPersonaLN()
        {
            _obtenerAnalisisPorPersonaAD = new ObtenerAnalisisPorPersonaAD();
        }
        public List<AnalisisPersonaDto> Obtener(int idDelPersonaABuscar)
        {
            List<AnalisisPersonaDto> laListaDeAnalisisPersona = _obtenerAnalisisPorPersonaAD.Obtener(idDelPersonaABuscar);
            return laListaDeAnalisisPersona;
        }
    }
}
