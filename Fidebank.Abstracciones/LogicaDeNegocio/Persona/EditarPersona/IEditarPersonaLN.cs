using Fidebank.Abstracciones.ModelosParaUI.Persona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.Persona.EditarPersona
{
    public interface IEditarPersonaLN
    {
        int Editar(PersonaDto laPersonaParaGuardar);
    }
}
