using Fidebank.Abstracciones.ModelosParaUI.Persona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.AccesoADatos.Persona.ListaDePersonas
{
    public interface IObtenerListaDePersonasAD
    {
        List<PersonaDto> Obtener();
    }
}
