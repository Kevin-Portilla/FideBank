using Fidebank.Abstracciones.ModelosParaUI.Persona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.AccesoADatos.Persona.EditarPersona
{
    public interface IEditarPersonaAD
    {
        int Editar(PersonaDto laPersonaParaGuardar);
    }
}
