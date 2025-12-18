using Fidebank.Abstracciones.ModelosParaUI.Persona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.AccesoADatos.Persona.AgregarPersona
{
    public interface IAgregarPersonaAD
    {
        Task<int> Agregar(PersonaDto laPersonaParaGuardar);
    }
}
