using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.AccesoADatos.Persona.EliminarPersona
{
    public interface IEliminarPersonaAD
    {
        int Eliminar(int idLaPersonaAEliminar);
    }
}
