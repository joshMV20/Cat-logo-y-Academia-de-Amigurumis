using CatálogoAcademiaDeAmigurumis.Abstracciones.Modelos.Curso;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace CatálogoAcademiaDeAmigurumis.UI.Controllers
{
    public class CursosController : Controller
    {
        // GET: Cursos
        public ActionResult Index()
        {
            return RedirectToAction("ObtenerLaListaDeCursos");
        }

        // GET: Cursos/ObtenerLaListaDeCursos 
        public ActionResult ObtenerLaListaDeCursos()
        {
            var lista = new List<CursoDto>()
            {
                new CursoDto()
                {
                    IdCurso = 1,
                    Nombre = "Iniciación al Amigurumi desde Cero",
                    Descripcion = "Aprende puntos básicos, anillo mágico, aumentos y disminuciones tejiendo tu primer osito.",
                    Nivel = "Principiante",
                    Modalidad = "Presencial",
                    FechaInicio = new DateTime(2026, 12, 5),
                    HoraInicio = "09:00 AM - 12:00 PM",
                    CupoMaximo = 10,
                    CuposDisponibles = 4,
                    Estado = "Programado",
                    IdDocente = 1
                },
                new CursoDto()
                {
                    IdCurso = 2,
                    Nombre = "Taller de Personajes y Articulaciones",
                    Descripcion = "Técnicas intermedias de cambio de color, bordado de expresiones y ensamblaje fino.",
                    Nivel = "Intermedio",
                    Modalidad = "Virtual",
                    FechaInicio = new DateTime(2026, 12, 10),
                    HoraInicio = "06:00 PM - 08:30 PM",
                    CupoMaximo = 8,
                    CuposDisponibles = 0,
                    Estado = "Programado",
                    IdDocente = 1
                },
                new CursoDto()
                {
                    IdCurso = 3,
                    Nombre = "Especial Navideño: Pesebre Tejido",
                    Descripcion = "Taller práctico de figuras navideñas en hilo de algodón mercerizado.",
                    Nivel = "Avanzado",
                    Modalidad = "Presencial",
                    FechaInicio = new DateTime(2026, 11, 20),
                    HoraInicio = "02:00 PM - 05:00 PM",
                    CupoMaximo = 8,
                    CuposDisponibles = 2,
                    Estado = "Cancelado",
                    IdDocente = 1
                }
            };

            return View(lista);
        }

        // GET: Cursos/DetalleCurso/5 
        public ActionResult DetalleCurso(int id)
        {
            var ejemplo = new CursoDto
            {
                IdCurso = id,
                Nombre = "Iniciación al Amigurumi desde Cero",
                Descripcion = "Aprende puntos básicos, anillo mágico, aumentos y disminuciones tejiendo tu primer osito de algodón paso a paso.",
                Nivel = "Principiante",
                Modalidad = "Presencial",
                FechaInicio = new DateTime(2026, 12, 5),
                HoraInicio = "09:00 AM - 12:00 PM",
                CupoMaximo = 10,
                CuposDisponibles = 4,
                Estado = "Programado",
                IdDocente = 1
            };

            return View(ejemplo);
        }

        // GET: Cursos/AgregarCurso 
        public ActionResult AgregarCurso()
        {
            return View();
        }

        // POST: Cursos/AgregarCurso
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AgregarCurso(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here
                return RedirectToAction("ObtenerLaListaDeCursos");
            }
            catch
            {
                return View();
            }
        }

        // GET: Cursos/EditarCurso/5 
        public ActionResult EditarCurso(int id)
        {
            var ejemplo = new CursoDto
            {
                IdCurso = id,
                Nombre = "Iniciación al Amigurumi desde Cero",
                Descripcion = "Aprende puntos básicos, anillo mágico, aumentos y disminuciones.",
                Nivel = "Principiante",
                Modalidad = "Presencial",
                FechaInicio = new DateTime(2026, 12, 5),
                HoraInicio = "09:00 AM - 12:00 PM",
                CupoMaximo = 10,
                CuposDisponibles = 4,
                Estado = "Programado",
                IdDocente = 1
            };

            return View(ejemplo);
        }

        // POST: Cursos/EditarCurso/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditarCurso(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here
                return RedirectToAction("ObtenerLaListaDeCursos");
            }
            catch
            {
                return View();
            }
        }

        // GET: Cursos/CancelarCurso/5 (HU-07)
        public ActionResult CancelarCurso(int id)
        {
            var ejemplo = new CursoDto
            {
                IdCurso = id,
                Nombre = "Iniciación al Amigurumi desde Cero",
                Descripcion = "Aprende puntos básicos, anillo mágico, aumentos y disminuciones.",
                Nivel = "Principiante",
                Modalidad = "Presencial",
                FechaInicio = new DateTime(2026, 12, 5),
                HoraInicio = "09:00 AM - 12:00 PM",
                CupoMaximo = 10,
                CuposDisponibles = 4,
                Estado = "Programado",
                IdDocente = 1
            };

            return View(ejemplo);
        }

        // POST: Cursos/CancelarCurso/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelarCurso(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add cancel logic here
                return RedirectToAction("ObtenerLaListaDeCursos");
            }
            catch
            {
                return View();
            }
        }
    }
}
