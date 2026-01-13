using Fidebank.Abstracciones.ModelosParaUI.AnalisisPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.AnalisisPersona.ObtenerAnalisisPorPersona
{
    public interface IObtenerAnalisisPorPersonaLN
    {
        List<AnalisisPersonaDto> Obtener(int idDelPersonaABuscar);
    }
}
