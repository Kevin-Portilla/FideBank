using Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.AgregarActividadFinanciera;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.EditarActividadFinanciera;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ListarActividadFinanciera;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ObtenerActividadadFinancieraPorId;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using FideBank.LogicaDeNegocio.ActividadFinanciera.AgregarActividadFinanciera;
using FideBank.LogicaDeNegocio.ActividadFinanciera.EditarActividadFinanciera;
using FideBank.LogicaDeNegocio.ActividadFinanciera.ListarActividadFinanciera;
using FideBank.LogicaDeNegocio.ActividadFinanciera.ObtenerActividadadFinancieraPorId;
using Fidebank.Abstracciones.LogicaDeNegocio.Bitacora.AgregarBitacora;
using Fidebank.Abstracciones.ModelosParaUI.Bitacora;
using FideBank.LogicaDeNegocio.Bitacora.AgregarBitacora;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadFinanciera.ObtenerActividadadFinancieraPorNombre;
using FideBank.LogicaDeNegocio.ActividadFinanciera.ObtenerActividadadFinancieraPorNombre;

namespace FideBank.UI.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ActividadFinancieraController : Controller
    {

        private readonly IAgregarActividadFinancieraLN _agregarActividadFinaLN;
        private readonly IListarActividadFinancieraLN _obtenerListaDeActividadFinaLN;
        private readonly IEditarActividadFinancieraLN _editarActividadFinaLN;
        private readonly IObtenerActividadadFinancieraPorIdLN _ObtenerActividadFinaPorIdLN;
        private readonly IAgregarBitacoraLN _agregarBitacoraLN;
        private readonly IObtenerActividadadFinancieraPorNombreLN _obtenerActividadadFinancieraPorNombreLN;

        public ActividadFinancieraController()
        {
            _agregarActividadFinaLN = new AgregarActividadFinancieraLN();
            _obtenerListaDeActividadFinaLN = new ListarActividadFinancieraLN();
            _editarActividadFinaLN = new EditarActividadFinancieraLN();
            _ObtenerActividadFinaPorIdLN = new ObtenerActividadadFinancieraPorIdLN();
            _agregarBitacoraLN = new AgregarBitacoraLN();
            _obtenerActividadadFinancieraPorNombreLN = new ObtenerActividadadFinancieraPorNombreLN();
        }
        // GET: ActividadFinanciera
        public ActionResult Index()
        {
            List<ActividadFinancieraDto> laListaDeActividadFina = _obtenerListaDeActividadFinaLN.Obtener();
            return View(laListaDeActividadFina);
        }

        // GET: ActividadFinanciera/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ActividadFinanciera/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ActividadFinanciera/Create
        [HttpPost]
        public async Task<ActionResult> Create(ActividadFinancieraDto laActividadFinaParaGuardar)
        {
            try
            {
                bool existe = _obtenerActividadadFinancieraPorNombreLN.Obtener(laActividadFinaParaGuardar.NombreActividadFinanciera);

                if (existe)
                {
                    ModelState.AddModelError(string.Empty, "Ya existe una actividad financiera con ese nombre.");
                    return View(laActividadFinaParaGuardar);
                }

                int cantidadDeFilasAfectadas = await _agregarActividadFinaLN.Agregar(laActividadFinaParaGuardar);

                if (cantidadDeFilasAfectadas > 0)
                {
                    BitacoraDto nuevaEntradaBitacora = new BitacoraDto
                    {
                        TablaDeEvento = "ACTIVIDAD_FINANCIERA",
                        TipoDeEvento = "Registrar",
                        FechaDeEvento = DateTime.Now,
                        DescripcionDeEvento = $"Se creó una nueva actividad financiera con nombre '{laActividadFinaParaGuardar.NombreActividadFinanciera}'.",
                        StackTrace = "Sin errores",
                        DatosAnteriores = null,
                        DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            laActividadFinaParaGuardar.NombreActividadFinanciera,
                            laActividadFinaParaGuardar.DescripcionActividadFinanciera,
                            laActividadFinaParaGuardar.NivelDeRiesgo,
                            laActividadFinaParaGuardar.FechaDeRegistro,
                            laActividadFinaParaGuardar.FechaDeModificacion,
                            laActividadFinaParaGuardar.Estado
                        })
                    };

                    await _agregarBitacoraLN.Agregar(nuevaEntradaBitacora);
                    TempData["mensaje"] = "La actividad financiera fue registrada correctamente.";
                    TempData["tipo"] = "success";
                }
                else
                {
                    TempData["mensaje"] = "No se pudo registrar la actividad financiera.";
                    TempData["tipo"] = "error";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                BitacoraDto errorBitacora = new BitacoraDto
                {
                    TablaDeEvento = "ACTIVIDAD_FINANCIERA",
                    TipoDeEvento = "Error",
                    FechaDeEvento = DateTime.Now,
                    DescripcionDeEvento = ex.Message,
                    StackTrace = ex.StackTrace,
                    DatosAnteriores = null,
                    DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        laActividadFinaParaGuardar.NombreActividadFinanciera,
                        laActividadFinaParaGuardar.DescripcionActividadFinanciera,
                        laActividadFinaParaGuardar.NivelDeRiesgo,
                        laActividadFinaParaGuardar.FechaDeRegistro,
                        laActividadFinaParaGuardar.FechaDeModificacion,
                        laActividadFinaParaGuardar.Estado
                    })
                };

                await _agregarBitacoraLN.Agregar(errorBitacora);

                TempData["mensaje"] = "Ocurrió un error al registrar la actividad financiera.";
                TempData["tipo"] = "error";

                return View();
            }
        }


        // GET: ActividadFinanciera/Edit/5
        public ActionResult Edit(int idDeLaActividadFinaABuscar)
        {
            ActividadFinancieraDto laActividadFinaEnBaseDeDatos = _ObtenerActividadFinaPorIdLN.Obtener(idDeLaActividadFinaABuscar);
            return View(laActividadFinaEnBaseDeDatos);
        }

        // POST: ActividadFinanciera/Edit/5
        [HttpPost]
        public async Task<ActionResult> Edit(ActividadFinancieraDto laActividadFinaParaGuardar)
        {
            try
            {
                ActividadFinancieraDto actividadAntesDeEditar = _ObtenerActividadFinaPorIdLN.Obtener(laActividadFinaParaGuardar.IdActividadFinanciera);

                int cantidadDeFilasAfectadas = _editarActividadFinaLN.Editar(laActividadFinaParaGuardar);

                if (cantidadDeFilasAfectadas > 0)
                {
                    BitacoraDto nuevaEntradaBitacora = new BitacoraDto
                    {
                        TablaDeEvento = "ACTIVIDAD_FINANCIERA",
                        TipoDeEvento = "Editar",
                        FechaDeEvento = DateTime.Now,
                        DescripcionDeEvento = $"Se editó la actividad financiera '{laActividadFinaParaGuardar.NombreActividadFinanciera}'.",
                        StackTrace = "Sin errores",
                        DatosAnteriores = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            actividadAntesDeEditar.NombreActividadFinanciera,
                            actividadAntesDeEditar.DescripcionActividadFinanciera,
                            actividadAntesDeEditar.NivelDeRiesgo,
                            actividadAntesDeEditar.FechaDeRegistro,
                            actividadAntesDeEditar.FechaDeModificacion,
                            actividadAntesDeEditar.Estado
                        }),
                        DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            laActividadFinaParaGuardar.NombreActividadFinanciera,
                            laActividadFinaParaGuardar.DescripcionActividadFinanciera,
                            laActividadFinaParaGuardar.NivelDeRiesgo,
                            laActividadFinaParaGuardar.FechaDeRegistro,
                            laActividadFinaParaGuardar.FechaDeModificacion,
                            laActividadFinaParaGuardar.Estado
                        })
                    };

                    await _agregarBitacoraLN.Agregar(nuevaEntradaBitacora);

                    TempData["mensaje"] = "La actividad financiera fue editada correctamente.";
                    TempData["tipo"] = "success";
                }
                else
                {
                    TempData["mensaje"] = "No se pudo editar la actividad financiera.";
                    TempData["tipo"] = "error";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                BitacoraDto errorBitacora = new BitacoraDto
                {
                    TablaDeEvento = "ACTIVIDAD_FINANCIERA",
                    TipoDeEvento = "Error",
                    FechaDeEvento = DateTime.Now,
                    DescripcionDeEvento = ex.Message,
                    StackTrace = ex.StackTrace,
                    DatosAnteriores = Newtonsoft.Json.JsonConvert.SerializeObject(
                        _ObtenerActividadFinaPorIdLN.Obtener(laActividadFinaParaGuardar.IdActividadFinanciera)
                    ),
                    DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(laActividadFinaParaGuardar)
                };

                await _agregarBitacoraLN.Agregar(errorBitacora);

                TempData["mensaje"] = "Ocurrió un error al editar la actividad financiera.";
                TempData["tipo"] = "error";

                return View();
            }
        }



        // GET: ActividadFinanciera/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ActividadFinanciera/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
