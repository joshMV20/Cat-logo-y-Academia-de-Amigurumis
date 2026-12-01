using CatálogoAcademiaDeAmigurumis.Abstracciones.Modelos.Inscripcion;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace CatálogoAcademiaDeAmigurumis.UI.Controllers
{
    public class InscripcionesController : Controller
    {
        // GET: Inscripciones
        public ActionResult Index()
        {
            return RedirectToAction("GestionarInscripciones");
        }

        // GET: Inscripciones/SolicitarInscripcion 
        public ActionResult SolicitarInscripcion(int? idCurso)
        {
            ViewBag.IdCursoSeleccionado = idCurso ?? 1;
            return View(new InscripcionACursoDto { IdCurso = idCurso ?? 1, FechaSolicitud = DateTime.Now });
        }

        // POST: Inscripciones/SolicitarInscripcion
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SolicitarInscripcion(FormCollection collection)
        {
            try
            {
                // TODO: Validar cédula única, generar código KRO-XXXXXXXX y asignar turno si hay lista de espera
                ViewBag.CodigoGenerado = "KRO-20260089";
                ViewBag.MensajeExito = "Solicitud registrada correctamente. Guarda tu código único para dar seguimiento o cancelar.";
                return View();
            }
            catch
            {
                return View();
            }
        }

        // GET: Inscripciones/GestionarInscripciones 
        public ActionResult GestionarInscripciones()
        {
            var lista = new List<InscripcionACursoDto>()
            {
                new InscripcionACursoDto
                {
                    IdInscripcion = 101,
                    IdCurso = 1,
                    IdEstudiante = 1,
                    FechaSolicitud = DateTime.Now.AddDays(-2),
                    Estado = "Pendiente de aprobación"
                },
                new InscripcionACursoDto
                {
                    IdInscripcion = 102,
                    IdCurso = 1,
                    IdEstudiante = 2,
                    FechaSolicitud = DateTime.Now.AddDays(-1),
                    Estado = "Aprobada"
                },
                new InscripcionACursoDto
                {
                    IdInscripcion = 103,
                    IdCurso = 2,
                    IdEstudiante = 3,
                    FechaSolicitud = DateTime.Now,
                    Estado = "Pendiente Lista de Espera"
                }
            };

            return View(lista);
        }

        // GET: Inscripciones/CancelarSolicitud 
        public ActionResult CancelarSolicitud()
        {
            return View();
        }

        // POST: Inscripciones/CancelarSolicitud
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelarSolicitud(FormCollection collection)
        {
            try
            {
                // TODO: Validar código KRO-, cédula y correo
                ViewBag.ResultadoCancelacion = "Tu solicitud pendiente ha sido cancelada y el turno fue liberado.";
                return View();
            }
            catch
            {
                return View();
            }
        }

        // GET: Inscripciones/SolicitarRetiro 
        public ActionResult SolicitarRetiro()
        {
            return View();
        }

        // POST: Inscripciones/SolicitarRetiro
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SolicitarRetiro(FormCollection collection)
        {
            try
            {
                ViewBag.ResultadoRetiro = "Solicitud de retiro enviada a revisión de la administradora.";
                return View();
            }
            catch
            {
                return View();
            }
        }
    }
}