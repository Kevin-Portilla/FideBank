using Fidebank.Abstracciones.AccesoADatos.PalabrasClaves.EditarPalabrasClaves;
using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.PalabrasClaves.EditarPalabrasClaves
{
    public class EditarPalabrasClavesAD : IEditarPalabrasClavesAD
    {
        private Contexto _elContexto;
        public EditarPalabrasClavesAD()
        {
            _elContexto = new Contexto();
        }

        public int Editar(PalabrasClavesDto laPalabraParaGuardar)
        {
            int cantidadDeFilasAfectadas = 0;
            PalabrasClavesAD laPalabraEnBaseDeDatos = _elContexto.PalabrasClave
                .Where(palabraABuscar =>
                palabraABuscar.IdPalabra == laPalabraParaGuardar.IdPalabra).FirstOrDefault();
            if (laPalabraEnBaseDeDatos != null)
            {
                laPalabraEnBaseDeDatos.Palabra = laPalabraParaGuardar.Palabra;
                laPalabraEnBaseDeDatos.Orden = laPalabraParaGuardar.Orden;
                laPalabraEnBaseDeDatos.FechaDeModificacion = laPalabraParaGuardar.FechaDeModificacion;
                cantidadDeFilasAfectadas = _elContexto.SaveChanges();
            }
            return cantidadDeFilasAfectadas;
        }
    }
}
