using CatálogoAcademiaDeAmigurumis.Abstracciones.Modelos.Curso;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CatálogoAcademiaDeAmigurumis.UI.Controllers
{
    public class CursoController : Controller
    {
        // GET: Curso
        public ActionResult ObtenerLaListaDeCursos()
        {
            var cursos = new List<CursoDto>()
    {
        new CursoDto
        {
            IdCurso = 1,
            Nombre = "Crochet Básico",
            Descripcion = "Aprende los fundamentos del crochet.",
            Nivel = "Principiante",
            Modalidad = "Virtual",
            FechaInicio = DateTime.Today,
            HoraInicio = new TimeSpan(18,0,0),
            CupoMaximo = 20,
            CuposDisponibles = 15,
            Estado = "Activo"
        },

        new CursoDto
        {
            IdCurso = 2,
            Nombre = "Amigurumis Intermedio",
            Descripcion = "Creación de personajes tejidos.",
            Nivel = "Intermedio",
            Modalidad = "Presencial",
            FechaInicio = DateTime.Today.AddDays(15),
            HoraInicio = new TimeSpan(14,0,0),
            CupoMaximo = 25,
            CuposDisponibles = 9,
            Estado = "Activo"
        }
    };

            return View(cursos);
        }

        // GET: Curso/Details/5
        public ActionResult DetalleCurso(int id)
        {
            var curso = new CursoDto
            {
                IdCurso = id,
                Nombre = "Amigurumis para Principiantes",

                Descripcion =
                    "Aprende desde cero las técnicas básicas para crear amigurumis y figuras tejidas a crochet.",

                Nivel = "Principiante",

                Modalidad = "Virtual",

                FechaInicio = DateTime.Today.AddDays(15),

                HoraInicio = new TimeSpan(18, 0, 0),

                CupoMaximo = 20,

                CuposDisponibles = 8,

                Estado = "Activo",

                IdDocente = 1
            };

            return View(curso);
        }

        // GET: Curso/Create
        public ActionResult RegistrarCurso()
        {
            return View();
        }

        // POST: Curso/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Curso/Edit/5
        public ActionResult EditarCurso(int id)
        {
            //bool tieneInscritos = true;

            //if (tieneInscritos)
            //{
            //    return RedirectToAction(
            //        "ModificarCurso",
            //        new { id = id });
            //}

            //return View();

            var curso = new CursoDto
            {
                IdCurso = id,
                Nombre = "Amigurumis para Principiantes",
                Descripcion = "Aprenda a crear amigurumis básicos.",
                Nivel = "Principiante",
                Modalidad = "Virtual",
                FechaInicio = DateTime.Today.AddDays(10),
                HoraInicio = new TimeSpan(18, 0, 0),
                CupoMaximo = 20,
                CuposDisponibles = 12,
                Estado = "Activo",
                IdDocente = 1
            };

            return View(curso);
        }

        // POST: Curso/Edit/5
        [HttpPost]
        public ActionResult EditarCurso(int id, FormCollection collection)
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





        // GET: Curso/Edit/5
        public ActionResult EditarCursoConInscritos(int id)
        {
            var modelo = new ModificacionCursoDTO
            {
                IdCurso = 1,

                FechaAnterior = DateTime.Today,

                FechaNueva = DateTime.Today.AddDays(7),

                HorarioAnterior = "6:00 PM",

                HorarioNuevo = "7:00 PM",

                ModalidadAnterior = "Virtual",

                ModalidadNueva = "Presencial",

                CantidadInscritos = 12
            };

            return View(modelo);
        }

        // POST: Curso/Edit/5
        [HttpPost]
        public ActionResult EditarCursoConInscritos(int id, FormCollection collection)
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



        // GET: Curso/Delete/5
        public ActionResult CancelarCurso(int id)
        {
            var curso = new CursoDto()
            {
                IdCurso = id,
                Nombre = "Amigurumis Intermedio",
                Descripcion = "Curso de ejemplo",
                Nivel = "Intermedio",
                Modalidad = "Virtual",
                FechaInicio = DateTime.Today.AddDays(10),
                HoraInicio = new TimeSpan(18, 0, 0),
                CupoMaximo = 20,
                CuposDisponibles = 8,
                Estado = "Activo",
                IdDocente = 1
            };

            return View(curso);
        }

        // POST: Curso/Delete/5
        [HttpPost]
        public ActionResult CancelarCurso(int id, FormCollection collection)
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
