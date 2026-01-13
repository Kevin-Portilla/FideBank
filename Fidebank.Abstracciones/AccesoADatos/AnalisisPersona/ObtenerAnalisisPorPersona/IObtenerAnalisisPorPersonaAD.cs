using Fidebank.Abstracciones.ModelosParaUI.AnalisisPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.AccesoADatos.AnalisisPersona.ObtenerAnalisisPorPersona
{
    public interface IObtenerAnalisisPorPersonaAD
    {
        List<AnalisisPersonaDto> Obtener(int idDelPersonaABuscar);
    }
}
