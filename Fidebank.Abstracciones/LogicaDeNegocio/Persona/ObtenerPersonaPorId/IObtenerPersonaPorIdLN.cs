using Fidebank.Abstracciones.ModelosParaUI.Persona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.Persona.ObtenerPersonaPorId
{
    public interface IObtenerPersonaPorIdLN
    {
        PersonaDto Obtener(int idDeLaPersonaABuscar);
    }
}
