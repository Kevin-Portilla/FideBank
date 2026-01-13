using Fidebank.Abstracciones.ModelosParaUI.AnalisisPersona;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.LogicaDeNegocio.AnalisisPersona.ListarAnalisisPersona
{
    public interface IListarAnalisisPersonaLN
    {
        List<AnalisisPersonaDto> Obtener();
    }
}
