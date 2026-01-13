using Fidebank.Abstracciones.AccesoADatos.AnalisisPersona.ListarAnalisisPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.AnalisisPersona.ListarAnalisisPersona;
using Fidebank.Abstracciones.ModelosParaUI.AnalisisPersona;
using FideBank.AccesoDatos.AnalisisPersona.ListarAnalisisPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.AnalisisPersona.ListarAnalisisPersona
{
    public class ListarAnalisisPersonaLN : IListarAnalisisPersonaLN
    {
        private IListarAnalisisPersonaAD _obtenerListaDeAnalisisPersonaAD;
        public ListarAnalisisPersonaLN()
        {
            _obtenerListaDeAnalisisPersonaAD = new ListarAnalisisPersonaAD();
        }
        public List<AnalisisPersonaDto> Obtener()
        {
            List<AnalisisPersonaDto> laListaDeAnalisisPersona = _obtenerListaDeAnalisisPersonaAD.Obtener();
            return laListaDeAnalisisPersona;
        }
    }
}
