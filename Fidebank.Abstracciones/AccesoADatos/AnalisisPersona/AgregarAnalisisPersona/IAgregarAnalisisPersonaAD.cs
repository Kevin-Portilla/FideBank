using Fidebank.Abstracciones.ModelosParaUI.AnalisisPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.AccesoADatos.AnalisisPersona.AgregarAnalisisPersona
{
    public interface IAgregarAnalisisPersonaAD
    {
        Task<int> Agregar(AnalisisPersonaDto elAnalisisPersonaParaGuardar);
    }
}
