using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fidebank.Abstracciones.ModelosParaUI.Bitacora
{
    public class BitacoraDto
    {
        public int IdEvento { get; set; }

        public string TablaDeEvento { get; set; }

		public string TipoDeEvento { get; set; }

		public DateTime FechaDeEvento { get; set; }

		public string DescripcionDeEvento { get; set; }

		public string StackTrace { get; set; }

		public string DatosAnteriores { get; set; }

		public string DatosPosteriores { get; set; }

    }
}
