using Fidebank.Abstracciones.ModelosParaUI.Persona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.AccesoADatos.Persona.ObtenerPersonaPorId
{
    public interface IObtenerPersonaPorIdAD
    {
        PersonaDto Obtener(int idDeLaPersonaABuscar);
    }
}
