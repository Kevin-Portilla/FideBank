using Fidebank.Abstracciones.AccesoADatos.Bitacora.ListadoBitacora;
using Fidebank.Abstracciones.LogicaDeNegocio.Bitacora.ListadoBitacora;
using Fidebank.Abstracciones.ModelosParaUI.Bitacora;
using FideBank.AccesoDatos.Bitacora.ListadoBitacora;
using FideBank.AccesoDatos.Entidades;
using FideBank.AccesoDatos.Persona.ListaDePersonas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.LogicaDeNegocio.Bitacora.ListadoBitacora
{
    public class ListadoBitacoraLN : IListadoBitacoraLN
    {
        private IListadoBitacoraAD _obtenerListaDeBitacoraAD;

        public ListadoBitacoraLN()
        {
            _obtenerListaDeBitacoraAD = new ListadoBitacoraAD();
        }
        public List<BitacoraDto> Obtener()
        {
            List<BitacoraDto> laListaDeBitacora = _obtenerListaDeBitacoraAD.Obtener();
            return laListaDeBitacora;
        }
    }
}
