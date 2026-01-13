using Fidebank.Abstracciones.AccesoADatos.ActividadFinanciera.EditarActividadFinanciera;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using FideBank.AccesoDatos.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FideBank.AccesoDatos.ActividadFinanciera.EditarActividadFinanciera
{
    public class EditarActividadFinancieraAD : IEditarActividadFinancieraAD
    {
        private Contexto _elContexto;
        public EditarActividadFinancieraAD()
        {
            _elContexto = new Contexto();
        }

        public int Editar(ActividadFinancieraDto laActividadFinaParaGuardar)
        {
            int cantidadDeFilasAfectadas = 0;
            ActividadFinancieraAD laActividadFinaEnBaseDeDatos = _elContexto.Actividades_Financiera
                .Where(actividadFinaABuscar =>
                actividadFinaABuscar.IdActividadFinanciera == laActividadFinaParaGuardar.IdActividadFinanciera).FirstOrDefault();
            if (laActividadFinaEnBaseDeDatos != null)
            {
                laActividadFinaEnBaseDeDatos.NombreActividadFinanciera = laActividadFinaParaGuardar.NombreActividadFinanciera;
                laActividadFinaEnBaseDeDatos.DescripcionActividadFinanciera = laActividadFinaParaGuardar.DescripcionActividadFinanciera;
                laActividadFinaEnBaseDeDatos.FechaDeModificacion = laActividadFinaParaGuardar.FechaDeModificacion;
                laActividadFinaEnBaseDeDatos.Estado = laActividadFinaParaGuardar.Estado;
                cantidadDeFilasAfectadas = _elContexto.SaveChanges();
            }
            return cantidadDeFilasAfectadas;
        }

    }
}
