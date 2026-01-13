using Fidebank.Abstracciones.AccesoADatos.ActividadPersona.ListaActividadesPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadPersona.ActualizarActividadPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadPersona.AgregarActividadPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.ActividadPersona.ObtenerActividadPersonaPorId;
using Fidebank.Abstracciones.LogicaDeNegocio.AnalisisPersona.AgregarAnalisisPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.AgregarArchivoAnalisis;
using Fidebank.Abstracciones.LogicaDeNegocio.ArchivosAnalisis.ListaDeArchivosAnalisis;
using Fidebank.Abstracciones.LogicaDeNegocio.Bitacora.AgregarBitacora;
using Fidebank.Abstracciones.LogicaDeNegocio.PalabrasClaves.ListaDePalabrasClaves;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.AgregarPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.AnalizarPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.EditarPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.EliminarPersona;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.ListaDePersonas;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.ObtenerActividadesFinancierasDisponibles;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.ObtenerPersonaPorId;
using Fidebank.Abstracciones.LogicaDeNegocio.Persona.ObtenerPersonaPorIdentificacion;
using Fidebank.Abstracciones.ModelosParaUI.ActividadFinanciera;
using Fidebank.Abstracciones.ModelosParaUI.ActividadPersona;
using Fidebank.Abstracciones.ModelosParaUI.AnalisisPersona;
using Fidebank.Abstracciones.ModelosParaUI.ArchivoAnalisis;
using Fidebank.Abstracciones.ModelosParaUI.Bitacora;
using Fidebank.Abstracciones.ModelosParaUI.PalabrasClaves;
using Fidebank.Abstracciones.ModelosParaUI.Persona;
using FideBank.LogicaDeNegocio.ActividadPersona.ActualizarActividadPersona;
using FideBank.LogicaDeNegocio.ActividadPersona.AgregarActividadPersona;
using FideBank.LogicaDeNegocio.ActividadPersona.ListaActividadPersona;
using FideBank.LogicaDeNegocio.ActividadPersona.ObtenerActividadesFinancieraDisponibles;
using FideBank.LogicaDeNegocio.ActividadPersona.ObtenerActividadPersonaPorId;
using FideBank.LogicaDeNegocio.AnalisisPersona.AgregarAnalisisPersona;
using FideBank.LogicaDeNegocio.ArchivosAnalisis.AgregarArchivoAnalisis;
using FideBank.LogicaDeNegocio.ArchivosAnalisis.ListaDeArchivosAnalisis;
using FideBank.LogicaDeNegocio.Bitacora.AgregarBitacora;
using FideBank.LogicaDeNegocio.PalabrasClaves.ListaDePalabrasClaves;
using FideBank.LogicaDeNegocio.Persona.AgregarPersona;
using FideBank.LogicaDeNegocio.Persona.AnalizarPersona;
using FideBank.LogicaDeNegocio.Persona.EditarPersona;
using FideBank.LogicaDeNegocio.Persona.EliminarPersona;
using FideBank.LogicaDeNegocio.Persona.ListaDePersonas;
using FideBank.LogicaDeNegocio.Persona.ObtenerPersonaPorId;
using FideBank.LogicaDeNegocio.Persona.ObtenerPersonaPorIdentificacion;
using FideBank.UI.ViewModels.ActividadFinanciera;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace FideBank.UI.Controllers
{
    [Authorize]
    public class PersonaController : Controller
    {
        private readonly IAgregarPersonaLN _agregarPersonaLN;
        private readonly IEditarPersonaLN _editarPersonaLN;
        private readonly IEliminarPersonaLN _eliminarPersonaLN;
        private readonly IObtenerListaDePersonasLN _obtenerListaDePersonasLN;
        private readonly IObtenerPersonaPorIdLN _obtenerPersonaPorIdLN;
        private readonly IAgregarBitacoraLN _agregarBitacoraLN;
        private readonly IObtenerPersonaPorIdentificacionLN _obtenerPersonaPorIdentificacionLN;
        private readonly IListaDeActividadPersonaLN _listaDeActividadPersonaLN;
        private readonly IObtenerActividadFinancierasDisponiblesLN _obtenerActividadesFinancierasDisponiblesLN;
        private readonly IAgregarActividadPersonaLN _agregarActividadPersonaLN;
        private readonly IActualizarActividadPersonaLN _actualizarActividadPersonaLN;
        private readonly IObtenerActividadPersonaPorIdLN _obtenerActividadPersonaPorIdLN;
        private readonly IObtenerListaDeArchivoAnalisisLN _obtenerArchivosAnalisisLN;
        private readonly IAnalizarPersonaLN _analizarPersonaLN;
        private readonly IListaDePalabrasClavesLN _obtenerListaDePalabraLN;
        private readonly IAgregarAnalisisPersonaLN _agregarAnalisisPersonaLN;

        public PersonaController()
        {
            _agregarPersonaLN = new AgregarPersonaLN();
            _editarPersonaLN = new EditarPersonaLN();
            _eliminarPersonaLN = new EliminarPersonaLN();
            _obtenerListaDePersonasLN = new ObtenerLaListaDePersonasLN();
            _obtenerPersonaPorIdLN = new ObtenerPersonaPorIdLN();
            _agregarBitacoraLN = new AgregarBitacoraLN();
            _obtenerPersonaPorIdentificacionLN = new ObtenerPersonaPorIdentificacionLN();
            _listaDeActividadPersonaLN = new ListaDeActividadPersonaLN();
            _obtenerActividadesFinancierasDisponiblesLN = new ObtenerActividadesFinancierasDisponiblesLN();
            _agregarActividadPersonaLN = new AgregarActividadPersonaLN();
            _actualizarActividadPersonaLN = new ActualizarActividadPersonaLN();
            _obtenerActividadPersonaPorIdLN = new ObtenerActividadPersonaPorIdLN();
            _obtenerArchivosAnalisisLN = new ObtenerListaDeArchivoAnalisisLN();
            _analizarPersonaLN = new AnalizarPersonaLN();
            _obtenerListaDePalabraLN = new ListaDePalabrasClavesLN();
            _agregarAnalisisPersonaLN = new AgregarAnalisisPersonaLN();

        }
        // GET: Persona
        [Authorize]
        public ActionResult ListaDePersonas()
        {
            List<PersonaDto> laListaDePersona = _obtenerListaDePersonasLN.Obtener();
            return View(laListaDePersona);
        }

        // GET: Persona/Details/5
        public ActionResult Details(int idDeLaPersonaABuscar)
        {
            PersonaDto laPersonaEnBaseDeDatos = _obtenerPersonaPorIdLN.Obtener(idDeLaPersonaABuscar);
            return View(laPersonaEnBaseDeDatos);
        }

        // GET: Persona/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Persona/Create
        [HttpPost]
        public async Task<ActionResult> Create(PersonaDto laPersonaParaGuardar)
        {
            try
            {
                bool existePersona = _obtenerPersonaPorIdentificacionLN.Obtener(laPersonaParaGuardar.IdentificacionPersona);

                if (existePersona)
                {
                    ModelState.AddModelError(string.Empty, "Ya existe una persona registrada con esa identificación.");
                    return View(laPersonaParaGuardar);
                }

                int cantidadDeFilasAfectadas = await _agregarPersonaLN.Agregar(laPersonaParaGuardar);

                if (cantidadDeFilasAfectadas > 0)
                {
                    BitacoraDto nuevaEntradaBitacora = new BitacoraDto
                    {
                        TablaDeEvento = "PERSONA",
                        TipoDeEvento = "Registrar",
                        FechaDeEvento = DateTime.Now,
                        DescripcionDeEvento = $"Se creó una nueva persona con identificación {laPersonaParaGuardar.IdentificacionPersona}.",
                        StackTrace = "Sin errores",
                        DatosAnteriores = null,
                        DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(laPersonaParaGuardar)
                    };

                    await _agregarBitacoraLN.Agregar(nuevaEntradaBitacora);

                   
                    TempData["mensaje"] = "La persona fue registrada correctamente.";
                    TempData["tipo"] = "success"; 
                }
                else
                {         
                    TempData["mensaje"] = "No se pudo registrar la persona.";
                    TempData["tipo"] = "error";
                }

                return RedirectToAction("ListaDePersonas");
            }
            catch (Exception ex)
            {
                BitacoraDto errorBitacora = new BitacoraDto
                {
                    TablaDeEvento = "PERSONA",
                    TipoDeEvento = "Error",
                    FechaDeEvento = DateTime.Now,
                    DescripcionDeEvento = ex.Message,
                    StackTrace = ex.StackTrace,
                    DatosAnteriores = null,
                    DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(laPersonaParaGuardar)
                };

                await _agregarBitacoraLN.Agregar(errorBitacora);

                TempData["mensaje"] = "Ocurrió un error al registrar la persona.";
                TempData["tipo"] = "error";

                return RedirectToAction("ListaDePersonas");
            }
        }



        // GET: Persona/Edit/5
        public ActionResult Edit(int idDeLaPersonaABuscar)
        {
            PersonaDto laPersonaEnBaseDeDatos = _obtenerPersonaPorIdLN.Obtener(idDeLaPersonaABuscar);
            return View(laPersonaEnBaseDeDatos);
        }

        // POST: Persona/Edit/5
        [HttpPost]
        public async Task<ActionResult> Edit(int idDeLaPersonaABuscar, PersonaDto laPersonaParaGuardar)
        {
            try
            {
                PersonaDto personaAntesDeEditar = _obtenerPersonaPorIdLN.Obtener(idDeLaPersonaABuscar);

                int cantidadDeFilasAfectadas = _editarPersonaLN.Editar(laPersonaParaGuardar);

                if (cantidadDeFilasAfectadas > 0)
                {
                    BitacoraDto nuevaEntradaBitacora = new BitacoraDto
                    {
                        TablaDeEvento = "PERSONA",
                        TipoDeEvento = "Editar",
                        FechaDeEvento = DateTime.Now,
                        DescripcionDeEvento = $"Se editó la persona con identificación {personaAntesDeEditar.IdentificacionPersona}.",
                        StackTrace = "Sin errores",
                        DatosAnteriores = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            personaAntesDeEditar.IdentificacionPersona,
                            personaAntesDeEditar.TipoIdentificacion,
                            personaAntesDeEditar.NombrePersona,
                            personaAntesDeEditar.PrimerApellidoPersona,
                            personaAntesDeEditar.SegundoApellidoPersona,
                            personaAntesDeEditar.Telefono,
                            personaAntesDeEditar.CorreoElectronico,
                            personaAntesDeEditar.Direccion,
                            personaAntesDeEditar.EstadoDeRiesgo,
                            personaAntesDeEditar.FechaDeRegistro,
                            personaAntesDeEditar.FechaDeModificacion,
                            personaAntesDeEditar.Estado
                        }),
                        DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            personaAntesDeEditar.IdentificacionPersona,
                            personaAntesDeEditar.TipoIdentificacion,
                            laPersonaParaGuardar.NombrePersona,
                            laPersonaParaGuardar.PrimerApellidoPersona,
                            laPersonaParaGuardar.SegundoApellidoPersona,
                            laPersonaParaGuardar.Telefono,
                            laPersonaParaGuardar.CorreoElectronico,
                            laPersonaParaGuardar.Direccion,
                            laPersonaParaGuardar.EstadoDeRiesgo,
                            laPersonaParaGuardar.FechaDeRegistro,
                            laPersonaParaGuardar.FechaDeModificacion,
                            laPersonaParaGuardar.Estado
                        })
                    };

                    await _agregarBitacoraLN.Agregar(nuevaEntradaBitacora);
                    TempData["mensaje"] = "La persona fue editada correctamente.";
                    TempData["tipo"] = "success";
                }
                else
                {
                    TempData["mensaje"] = "No se pudo editar la persona.";
                    TempData["tipo"] = "error";
                }

                return RedirectToAction("ListaDePersonas");
            }
            catch (Exception ex)
            {
                BitacoraDto errorBitacora = new BitacoraDto
                {
                    TablaDeEvento = "PERSONA",
                    TipoDeEvento = "Error",
                    FechaDeEvento = DateTime.Now,
                    DescripcionDeEvento = ex.Message,
                    StackTrace = ex.StackTrace,
                    DatosAnteriores = Newtonsoft.Json.JsonConvert.SerializeObject(
                        _obtenerPersonaPorIdLN.Obtener(idDeLaPersonaABuscar)
                    ),
                    DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(laPersonaParaGuardar)
                };

                await _agregarBitacoraLN.Agregar(errorBitacora);

                TempData["mensaje"] = "Ocurrió un error al editar la persona.";
                TempData["tipo"] = "error";

                return View();
            }
        }

        public async Task<ActionResult> AnalizarPersona(int idDeLaPersonaABuscar)
        {
            try
            {
                PersonaDto laPersonaEnBaseDeDatos = _obtenerPersonaPorIdLN.Obtener(idDeLaPersonaABuscar);
                List<ArchivoAnalisisDto> laListaDeArchivosAnalisis = _obtenerArchivosAnalisisLN.Obtener();
                List<PalabrasClavesDto> laListaDePalabras = _obtenerListaDePalabraLN.Obtener();
                List<ActividadFinancieraDto> actividadesDisponibles = _obtenerActividadesFinancierasDisponiblesLN.ObtenerActividadesFinancierasDisponibles(idDeLaPersonaABuscar);
                AnalisisPersonaDto elAnalisisGenerado = _analizarPersonaLN.Analizar(laPersonaEnBaseDeDatos, laListaDeArchivosAnalisis, laListaDePalabras, actividadesDisponibles);
                if (elAnalisisGenerado != null)
                {
                    int cantidadDeFilasAfectadas = await _agregarAnalisisPersonaLN.Agregar(elAnalisisGenerado);
                    if (cantidadDeFilasAfectadas > 0)
                    {
                        BitacoraDto nuevaEntradaBitacora = new BitacoraDto
                        {
                            TablaDeEvento = "ANALISIS_PERSONA",
                            TipoDeEvento = "Agregar",
                            FechaDeEvento = DateTime.Now,
                            DescripcionDeEvento = $"Se generó y guardó un nuevo análisis para la persona con ID {idDeLaPersonaABuscar}.",
                            StackTrace = "Sin errores",
                            DatosAnteriores = "",
                            DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(new
                            {
                                elAnalisisGenerado.IdAnalisis,
                                elAnalisisGenerado.IdPersona,
                                elAnalisisGenerado.NivelDeRiesgoGenerado,
                                elAnalisisGenerado.TotalDePalabrasClaveEncontradas,
                                elAnalisisGenerado.CantidadDeArchivosEmparejados,
                                elAnalisisGenerado.FechaDeAnalisis,
                                elAnalisisGenerado.Comentario
                            })
                        };
                        await _agregarBitacoraLN.Agregar(nuevaEntradaBitacora);

                        // CAMBIO AQUÍ: Usar "mensaje" en lugar de "mensajeLoading"
                        TempData["mensaje"] = "El análisis se realizó correctamente";
                        TempData["tipo"] = "success";
                    }
                    else
                    {
                        TempData["mensaje"] = "El análisis no se realizó correctamente";
                        TempData["tipo"] = "error";
                    }
                }
                return RedirectToAction("ListaAnalisisPersona", "AnalisisPersona");
            }
            catch (Exception ex)
            {
                BitacoraDto errorBitacora = new BitacoraDto
                {
                    TablaDeEvento = "ANALISIS_PERSONA",
                    TipoDeEvento = "Error",
                    FechaDeEvento = DateTime.Now,
                    DescripcionDeEvento = ex.Message,
                    StackTrace = ex.StackTrace,
                    DatosAnteriores = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        IdPersona = idDeLaPersonaABuscar
                    }),
                    DatosPosteriores = "No se generó el análisis debido al error."
                };
                await _agregarBitacoraLN.Agregar(errorBitacora);
                TempData["mensaje"] = "Ocurrió un error al realizar el análisis";
                TempData["tipo"] = "error";
                return RedirectToAction("ListaAnalisisPersona", "AnalisisPersona");
            }
        }


        // GET: Persona/Delete/5
        public ActionResult Delete(int idDeLaPersonaABuscar)
        {
            PersonaDto laPersonaEnBaseDeDatos = _obtenerPersonaPorIdLN.Obtener(idDeLaPersonaABuscar);
            return View(laPersonaEnBaseDeDatos);
        }

        // POST: Persona/Delete/5
        [HttpPost]
        public ActionResult Delete(int idLaPersonaAEliminar, PersonaDto laPersonaParaEliminar)
        {
            try
            {
                int cantidadDeFilasAfectadas = _eliminarPersonaLN.Eliminar(idLaPersonaAEliminar);
                return RedirectToAction("ListaDePersonas");
            }
            catch
            {
                return View();
            }
        }

        public ActionResult ListaDeActividadPersona(int IdPersona)
        {
            List<ActividadPersonaDto> laListaDeActividadesPersona = _listaDeActividadPersonaLN.Obtener(IdPersona);

            ViewBag.IdPersonaActual = (int)IdPersona;

            return View(laListaDeActividadesPersona);
        }

        public ActionResult AgregarActividadPersona(int IdPersona)
        {
            var viewModel = new ActividadFinancieraViewModel
            {
                IdPersona = IdPersona
            };

            try
            {
                List<ActividadFinancieraDto> actividadesDisponibles = _obtenerActividadesFinancierasDisponiblesLN.ObtenerActividadesFinancierasDisponibles(IdPersona);

                viewModel.ListaActividades = actividadesDisponibles.Select(act => new System.Web.Mvc.SelectListItem
                {
                    Value = act.IdActividadFinanciera.ToString(),
                    Text = act.NombreActividadFinanciera
                }).ToList();
            }
            catch (Exception ex)
            {

            }

            return View(viewModel);
        }

        [HttpPost]
        public async Task<ActionResult> GuardarActividadPersona(ActividadFinancieraViewModel elViewModel)
        {
            try
            {

                var laActividadParaGuardar = new ActividadPersonaDto
                {
                    IdActividadFinanciera = elViewModel.IdActividadSeleccionada,
                    IdPersona = elViewModel.IdPersona
                };

                int filasAfectadas = await _agregarActividadPersonaLN.Agregar(laActividadParaGuardar);

                if (filasAfectadas > 0)
                {
                    BitacoraDto nuevaEntradaBitacora = new BitacoraDto
                    {
                        TablaDeEvento = "ACTIVIDAD_PERSONA",
                        TipoDeEvento = "Agregar",
                        FechaDeEvento = DateTime.Now,
                        DescripcionDeEvento = $"Se agregó la actividad financiera con ID {elViewModel.IdActividadSeleccionada} a la persona con ID {elViewModel.IdPersona}.",
                        StackTrace = "Sin errores",
                        DatosAnteriores = "Sin datos anteriores (nuevo registro).",
                        DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            elViewModel.IdPersona,
                            elViewModel.IdActividadSeleccionada
                        })
                    };

                    await _agregarBitacoraLN.Agregar(nuevaEntradaBitacora);
                }

                return RedirectToAction("ListaDeActividadPersona", new { IdPersona = elViewModel.IdPersona });
            }
            catch (Exception ex)
            {
                BitacoraDto errorBitacora = new BitacoraDto
                {
                    TablaDeEvento = "ACTIVIDAD_PERSONA",
                    TipoDeEvento = "Error",
                    FechaDeEvento = DateTime.Now,
                    DescripcionDeEvento = ex.Message,
                    StackTrace = ex.StackTrace,
                    DatosAnteriores = "",
                    DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        elViewModel.IdPersona,
                        elViewModel.IdActividadSeleccionada
                    })
                };

                await _agregarBitacoraLN.Agregar(errorBitacora);

                return View(elViewModel);
            }
        }


        public ActionResult ActualizarEstadoActividadPersona(int idActividadPersona)
        {
            ActividadPersonaDto laActividadPersonaEnBaseDeDatos = _obtenerActividadPersonaPorIdLN.Obtener(idActividadPersona);
            return View(laActividadPersonaEnBaseDeDatos);
        }

        [HttpPost]
        public async Task<ActionResult> ActualizarEstadoActividadPersona(ActividadPersonaDto laActividadPersonaParaGuardar)
        {
            try
            {
                ActividadPersonaDto actividadAntesDeActualizar = _obtenerActividadPersonaPorIdLN.Obtener(
                    laActividadPersonaParaGuardar.IdActividadPersona
                );

                int cantidadDeFilasAfectadas = _actualizarActividadPersonaLN.ActualizarEstado(laActividadPersonaParaGuardar);

                if (cantidadDeFilasAfectadas > 0)
                {
                    BitacoraDto nuevaEntradaBitacora = new BitacoraDto
                    {
                        TablaDeEvento = "ACTIVIDAD_PERSONA",
                        TipoDeEvento = "Actualizar Estado",
                        FechaDeEvento = DateTime.Now,
                        DescripcionDeEvento = $"Se actualizó el estado de la actividad con ID {laActividadPersonaParaGuardar.IdActividadPersona} " +
                                               $"perteneciente a la persona con ID {laActividadPersonaParaGuardar.IdPersona}.",
                        StackTrace = "Sin errores",
                        DatosAnteriores = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            actividadAntesDeActualizar.IdActividadPersona,
                            actividadAntesDeActualizar.IdPersona,
                            EstadoAnterior = actividadAntesDeActualizar.Estado
                        }),
                        DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            laActividadPersonaParaGuardar.IdActividadPersona,
                            laActividadPersonaParaGuardar.IdPersona,
                            EstadoNuevo = laActividadPersonaParaGuardar.Estado
                        })
                    };

                    await _agregarBitacoraLN.Agregar(nuevaEntradaBitacora);
                }

                return RedirectToAction("ListaDeActividadPersona", new { IdPersona = laActividadPersonaParaGuardar.IdPersona });
            }
            catch (Exception ex)
            {            
                BitacoraDto errorBitacora = new BitacoraDto
                {
                    TablaDeEvento = "ACTIVIDAD_PERSONA",
                    TipoDeEvento = "Error",
                    FechaDeEvento = DateTime.Now,
                    DescripcionDeEvento = ex.Message,
                    StackTrace = ex.StackTrace,
                    DatosAnteriores = Newtonsoft.Json.JsonConvert.SerializeObject(
                        _obtenerActividadPersonaPorIdLN.Obtener(laActividadPersonaParaGuardar.IdActividadPersona)
                    ),
                    DatosPosteriores = Newtonsoft.Json.JsonConvert.SerializeObject(laActividadPersonaParaGuardar)
                };

                await _agregarBitacoraLN.Agregar(errorBitacora);

                ModelState.AddModelError("", "Ocurrió un error al actualizar el estado: " + ex.Message);

                return View(laActividadPersonaParaGuardar);
            }
        }

    }
}
