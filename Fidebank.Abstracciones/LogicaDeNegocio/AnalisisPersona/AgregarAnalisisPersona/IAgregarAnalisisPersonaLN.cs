using Fidebank.Abstracciones.ModelosParaUI.AnalisisPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.AnalisisPersona.AgregarAnalisisPersona
{
    public interface IAgregarAnalisisPersonaLN
    {
        Task<int> Agregar(AnalisisPersonaDto elAnalisisPersonaParaGuardar);
    }
}
