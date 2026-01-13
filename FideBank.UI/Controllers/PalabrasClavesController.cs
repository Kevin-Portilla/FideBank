using Fidebank.Abstracciones.LogicaDeNegocio.Bitacora.AgregarBitacora;
using Fidebank.Abstracciones.LogicaDeNegocio.PalabrasClaves.AgregarPalabrasClaves;
using Fidebank.Abstracciones.LogicaDeNegocio.PalabrasClaves.EditarPalabrasClaves;
using Fidebank.Abstracciones.LogicaDeNegocio.PalabrasClaves.ListaDePalabrasClaves;
using Fidebank.Abstracciones.LogicaDeNegocio.PalabrasClaves.ObtenerPalabrasClavesPorId;
using Fidebank.Abstracciones.LogicaDeNegocio.PalabrasClaves.ObtenerPalabrasClavesPorPalabra;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.ListaDePersonas;
using Fidebank.Abstracciones.ModelosParaUI.Bitacora;
using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.LogicaDeNegocio.Bitacora.AgregarBitacora;
using FideBank.LogicaDeNegocio.PalabrasClaves.AgregarPalabrasClaves;
using FideBank.LogicaDeNegocio.PalabrasClaves.EditarPalabrasClaves;
using FideBank.LogicaDeNegocio.PalabrasClaves.ListaDePalabrasClaves;
using FideBank.LogicaDeNegocio.PalabrasClaves.ObtenerPalabrasClavesPorId;
using FideBank.LogicaDeNegocio.PalabrasClaves.ObtenerPalabrasClavesPorPalabra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace FideBank.UI.Controllers
{
    [Authorize]
    public class PalabrasClavesController : Controller
    {
        private readonly IAgregarPalabrasClavesLN _agregarPalabraLN;
        private readonly IEditarPalabrasClavesLN _editarPalabraLN;
        private readonly IListaDePalabrasClavesLN _obtenerListaDePalabraLN;
        private readonly IObtenerPalabrasClavesPorIdLN _obtenerListaDePalabraPorIdLN;
        private readonly IAgregarBitacoraLN _agregarBitacoraLN;
        private readonly IObtenerPalabrasClavesPorPalabraLN _obtenerPalabraPorPalabraLN;

        public PalabrasClavesController()
        {
            _agregarPalabraLN = new AgregarPalabrasClavesLN();
            _editarPalabraLN = new EditarPalabrasClavesLN();
            _obtenerListaDePalabraLN = new ListaDePalabrasClavesLN();
            _obtenerListaDePalabraPorIdLN = new ObtenerPalabrasClavesPorIdLN();
            _agregarBitacoraLN = new AgregarBitacoraLN();
            _obtenerPalabraPorPalabraLN = new ObtenerPalabrasClavesPorPalabraLN();
        }
        // GET: PalabrasClaves
        public ActionResult ListaDePalabrasClaves()
        {
            List<PalabrasClavesDto> laListaDePalabras = _obtenerListaDePalabraLN.Obtener();
            return View(laListaDePalabras);
        }

        // GET: PalabrasClaves/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: PalabrasClaves/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PalabrasClaves/Create
        [HttpPost]
        public async Task<ActionResult> Create(PalabrasClavesDto laPalabraParaGuardar)
        {
            try
            {               
                bool existe = _obtenerPalabraPorPalabraLN.Obtener(laPalabraParaGuardar.Palabra);

                if (existe)
                {
                    ModelState.AddModelError(string.Empty, "La palabra clave ya existe en el sistema.");
                    return View(laPalabraParaGuardar);
                }

                int cantidadDeFilasAfectadas = await _agregarPalabraLN.Agregar(laPalabraParaGuardar);

                if (cantidadDeFilasAfectadas > 0)
                {
                    BitacoraDto nuevaEntradaBitacora = new BitacoraDto
                    {
                        TablaDeEvento = "PALABRAS_CLAVES",
                        TipoDeEvento = "Registrar",
                        FechaDeEvento = DateTime.Now,
                        DescripcionDeEvento = $"Se creó una nueva palabra clave: {laPalabraParaGuardar.Palabra}.",
                        StackTrace = "Sin errores",
                        DatosAnteriores = null,
                        DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            laPalabraParaGuardar.Palabra,
                            laPalabraParaGuardar.Orden,
                            laPalabraParaGuardar.FechaDeRegistro,
                            laPalabraParaGuardar.FechaDeModificacion,
                            laPalabraParaGuardar.Estado
                        })
                    };

                    await _agregarBitacoraLN.Agregar(nuevaEntradaBitacora);
                    TempData["mensaje"] = "La palabra fue registrada correctamente.";
                    TempData["tipo"] = "success";
                }
                else
                {
                    TempData["mensaje"] = "No se pudo registrar la palabra.";
                    TempData["tipo"] = "error";
                }

                return RedirectToAction("ListaDePalabrasClaves");
            }
            catch (Exception ex)
            {
                BitacoraDto errorBitacora = new BitacoraDto
                {
                    TablaDeEvento = "PALABRAS_CLAVES",
                    TipoDeEvento = "Error",
                    FechaDeEvento = DateTime.Now,
                    DescripcionDeEvento = ex.Message,
                    StackTrace = ex.StackTrace,
                    DatosAnteriores = null,
                    DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(laPalabraParaGuardar)
                };

                await _agregarBitacoraLN.Agregar(errorBitacora);

                TempData["mensaje"] = "Ocurrió un error al registrar la palabra.";
                TempData["tipo"] = "error";

                return View(laPalabraParaGuardar);
            }
        }


        // GET: PalabrasClaves/Edit/5
        public ActionResult Edit(int idDelaPalabraABuscar)
        {
            PalabrasClavesDto laPalabraEnBaseDeDatos = _obtenerListaDePalabraPorIdLN.Obtener(idDelaPalabraABuscar);
            return View(laPalabraEnBaseDeDatos);
        }

        // POST: PalabrasClaves/Edit/5
        [HttpPost]
        public async Task<ActionResult> Edit(int idDelaPalabraABuscar, PalabrasClavesDto laPalabraParaGuardar)
        {
            try
            {
                PalabrasClavesDto palabraAntesDeEditar = _obtenerListaDePalabraPorIdLN.Obtener(idDelaPalabraABuscar);

                int cantidadDeFilasAfectadas = _editarPalabraLN.Editar(laPalabraParaGuardar);

                if (cantidadDeFilasAfectadas > 0)
                {
                    BitacoraDto nuevaEntradaBitacora = new BitacoraDto
                    {
                        TablaDeEvento = "PALABRAS_CLAVES",
                        TipoDeEvento = "Editar",
                        FechaDeEvento = DateTime.Now,
                        DescripcionDeEvento = $"Se editó la palabra clave {palabraAntesDeEditar.Palabra}.",
                        StackTrace = "Sin errores",
                        DatosAnteriores = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            palabraAntesDeEditar.Palabra,
                            palabraAntesDeEditar.Orden,
                            palabraAntesDeEditar.FechaDeRegistro,
                            palabraAntesDeEditar.FechaDeModificacion,
                            palabraAntesDeEditar.Estado
                        }),
                        DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            laPalabraParaGuardar.Palabra,
                            laPalabraParaGuardar.Orden,
                            laPalabraParaGuardar.FechaDeRegistro,
                            laPalabraParaGuardar.FechaDeModificacion,
                            laPalabraParaGuardar.Estado
                        })
                    };

                    await _agregarBitacoraLN.Agregar(nuevaEntradaBitacora);
                    TempData["mensaje"] = "La palabra fue editada correctamente.";
                    TempData["tipo"] = "success";
                }
                else
                {
                    TempData["mensaje"] = "No se pudo editar la palabra.";
                    TempData["tipo"] = "error";
                }

            return RedirectToAction("ListaDePalabrasClaves");
            }
            catch (Exception ex)
            {
                BitacoraDto errorBitacora = new BitacoraDto
                {
                    TablaDeEvento = "PALABRAS_CLAVES",
                    TipoDeEvento = "Error",
                    FechaDeEvento = DateTime.Now,
                    DescripcionDeEvento = ex.Message,
                    StackTrace = ex.StackTrace,
                    DatosAnteriores = Newtonsoft.Json.JsonConvert.SerializeObject(
                        _obtenerListaDePalabraPorIdLN.Obtener(idDelaPalabraABuscar)
                    ),
                    DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(laPalabraParaGuardar)
                };

                await _agregarBitacoraLN.Agregar(errorBitacora);

                TempData["mensaje"] = "Ocurrió un error al editar la palabra.";
                TempData["tipo"] = "error";

                return View(laPalabraParaGuardar);
            }
        }


        // GET: PalabrasClaves/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: PalabrasClaves/Delete/5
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
