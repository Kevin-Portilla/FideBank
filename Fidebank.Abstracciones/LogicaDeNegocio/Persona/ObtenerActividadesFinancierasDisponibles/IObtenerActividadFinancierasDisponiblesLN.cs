using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.Persona.ObtenerActividadesFinancierasDisponibles
{
    public interface IObtenerActividadFinancierasDisponiblesLN
    {
        List<ActividadFinancieraDto> ObtenerActividadesFinancierasDisponibles(int IdPersona);
    }
}
