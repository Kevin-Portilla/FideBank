using Fidebank.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.AgregarArchivoAnalisis;
using Fidebank.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.ListaDeArchivosAnalisis;
using Fidebank.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivoAnalisisPorId;
using Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis;
using FideBank.LogicaDeNegocio.ArchivosAnalisis.AgregarArchivoAnalisis;
using FideBank.LogicaDeNegocio.ArchivosAnalisis.ListaDeArchivosAnalisis;
using FideBank.LogicaDeNegocio.ArchivosAnalisis.ObtenerArchivosAnalisisPorId;
using Fidebank.Abstracciones.LogicaDeNegocio.Bitacora.AgregarBitacora;
using Fidebank.Abstracciones.ModelosParaUI.Bitacora;
using FideBank.LogicaDeNegocio.Bitacora.AgregarBitacora;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace FideBank.UI.Controllers
{
    [Authorize]
    public class ArchivoAnalisisController : Controller
    {
        private readonly IAgregarArchivoAnalisisLN _agregarArchivoAnalisisLN;
        private readonly IObtenerListaDeArchivoAnalisisLN _obtenerListaDeArchivoAnalisisLN;
        private readonly IObtenerArchivoAnalisisPorIDLN _obtenerArchivoAnalisisPorIDLN;
        private readonly IAgregarBitacoraLN _agregarBitacoraLN;

        public ArchivoAnalisisController()
        {
            _agregarArchivoAnalisisLN = new AgregarArchivoAnalisisLN();
            _obtenerListaDeArchivoAnalisisLN = new ObtenerListaDeArchivoAnalisisLN();
            _obtenerArchivoAnalisisPorIDLN = new ObtenerArchivoAnalisisPorIDLN();
            _agregarBitacoraLN = new AgregarBitacoraLN();
        }

        // GET: ArchivoAnalisis
        public ActionResult ListaArchivosAnalisis()
        {
            List<ArchivoAnalisisDto> laListaDeArchivosAnalisis = _obtenerListaDeArchivoAnalisisLN.Obtener();
            return View(laListaDeArchivosAnalisis);
        }

        // GET: ArchivoAnalisis/Details/5
        public ActionResult Details(int idDelArchivoAnalisisABuscar)
        {
            ArchivoAnalisisDto elArchivoAnalisisEnBaseDeDatos = _obtenerArchivoAnalisisPorIDLN.Obtener(idDelArchivoAnalisisABuscar);
            return View(elArchivoAnalisisEnBaseDeDatos);
        }

        // GET: ArchivoAnalisis/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ArchivoAnalisis/Create
        // POST: ArchivoAnalisis/Create
        [HttpPost]
        public async Task<ActionResult> Create(ArchivoAnalisisDto elArchivoAnalisisParaGuardar)
        {
            try
            {
                int cantidadDeFilasAfectadas = await _agregarArchivoAnalisisLN.Agregar(elArchivoAnalisisParaGuardar);

                if (cantidadDeFilasAfectadas > 0)
                {
                    // ✅ Registro en bitácora si la inserción fue exitosa
                    BitacoraDto nuevaEntradaBitacora = new BitacoraDto
                    {
                        TablaDeEvento = "ARCHIVO_ANALISIS",
                        TipoDeEvento = "Registrar",
                        FechaDeEvento = DateTime.Now,
                        DescripcionDeEvento = $"Se creó un nuevo archivo de análisis con nombre '{elArchivoAnalisisParaGuardar.Nombre}'.",
                        StackTrace = "Sin errores",
                        DatosAnteriores = null,
                        DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            elArchivoAnalisisParaGuardar.Nombre,
                            elArchivoAnalisisParaGuardar.TextoDelArchivo,
                            elArchivoAnalisisParaGuardar.Fuente,
                            elArchivoAnalisisParaGuardar.FechaDeRegistro
                        })
                    };

                    await _agregarBitacoraLN.Agregar(nuevaEntradaBitacora);

                    TempData["mensaje"] = "El archivo analisis fue registrada correctamente.";
                    TempData["tipo"] = "success";
                }
                else
                {
                    TempData["mensaje"] = "No se pudo registrar el archivo analisis.";
                    TempData["tipo"] = "error";
                }

                return RedirectToAction("ListaArchivosAnalisis");
            }
            catch (Exception ex)
            {
                BitacoraDto errorBitacora = new BitacoraDto
                {
                    TablaDeEvento = "ARCHIVO_ANALISIS",
                    TipoDeEvento = "Error",
                    FechaDeEvento = DateTime.Now,
                    DescripcionDeEvento = ex.Message,
                    StackTrace = ex.StackTrace,
                    DatosAnteriores = null,
                    DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        elArchivoAnalisisParaGuardar.Nombre,
                        elArchivoAnalisisParaGuardar.TextoDelArchivo,
                        elArchivoAnalisisParaGuardar.Fuente,
                        elArchivoAnalisisParaGuardar.FechaDeRegistro
                    })
                };

                await _agregarBitacoraLN.Agregar(errorBitacora);

                TempData["mensaje"] = "Ocurrió un error al registrar el archivo analisis.";
                TempData["tipo"] = "error";

                return View();
            }
        }


        // GET: ArchivoAnalisis/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ArchivoAnalisis/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: ArchivoAnalisis/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ArchivoAnalisis/Delete/5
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
