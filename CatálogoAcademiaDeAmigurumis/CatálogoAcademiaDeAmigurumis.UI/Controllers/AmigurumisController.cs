using CatálogoAcademiaDeAmigurumis.Abstracciones.Modelos.Amigurumi;
using CatálogoAcademiaDeAmigurumis.Abstracciones.Modelos.Curso;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CatálogoAcademiaDeAmigurumis.UI.Controllers
{
    public class AmigurumisController : Controller
    {
        // GET: Amigurumis 
        public ActionResult Index()
        {
            return RedirectToAction("ObtenerLaListaDeAmigurumis");
        }

        // GET: Amigurumis/ObtenerLaListaDeAmigurumis
        public ActionResult ObtenerLaListaDeAmigurumis()
        {
            var lista = new List<AmigurumiDto>()
            {
                new AmigurumiDto()
                {
                    IdAmigurumi = 1,
                    Nombre = "Conejo Rosa",
                    Descripcion = "Tejido a mano",
                    Tamano = "30 cm",
                    Tecnica = "Crochet",
                    Precio = 12000,
                    Estado = "Disponible",
                    ImagenPrincipal = "~/Imagenes/OsoKroche.png"
                },
                new AmigurumiDto()
                {
                    IdAmigurumi = 2,
                    Nombre = "Oso Panda",
                    Descripcion = "Hecho en algodón",
                    Tamano = "25 cm",
                    Tecnica = "Amigurumi",
                    Precio = 18000,
                    Estado = "Agotado",
                    ImagenPrincipal = "~/Imagenes/OsoKroche.png"
                }
            };

            return View(lista);
        }

        // GET: Amigurumis/DetalleAmigurumi/5
        public ActionResult DetalleAmigurumi(int id)
        {
            var ejemplo = new AmigurumiDto
            {
                IdAmigurumi = id,
                Nombre = "Conejo Rosa",
                Descripcion = "Tejido a mano",
                Tamano = "30 cm",
                Tecnica = "Crochet",
                Precio = 12000,
                Estado = "Disponible",
                ImagenPrincipal = "~/Imagenes/OsoKroche.png"
            };

            return View(ejemplo);
        }

        // GET: Amigurumis/AgregarAmigurumi
        public ActionResult AgregarAmigurumi()
        {
            return View();
        }

        // POST: Amigurumis/AgregarAmigurumi
        [HttpPost]
        public ActionResult AgregarAmigurumi(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("ObtenerLaListaDeAmigurumis");
            }
            catch
            {
                return View();
            }
        }

        // GET: Amigurumis/EditarAmigurumi/5
        public ActionResult EditarAmigurumi(int id)
        {
            var ejemplo = new AmigurumiDto
            {
                IdAmigurumi = id,
                Nombre = "Oso Tejido",
                Descripcion = "Producto de demostración",
                Tamano = "25 cm",
                Tecnica = "Crochet",
                Precio = 15000,
                Estado = "Disponible",
                ImagenPrincipal = "~/Imagenes/OsoKroche.png"
            };

            return View(ejemplo);
        }

        // POST: Amigurumis/EditarAmigurumi/5
        [HttpPost]
        public ActionResult EditarAmigurumi(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("ObtenerLaListaDeAmigurumis");
            }
            catch
            {
                return View();
            }
        }



        // GET: Amigurumis/EliminarAmigurumi/5
        public ActionResult EliminarAmigurumi(int id)
        {
            var ejemplo = new AmigurumiDto
            {
                IdAmigurumi = id,
                Nombre = "Conejo Rosa",
                Descripcion = "Tejido a mano",
                Tamano = "30 cm",
                Tecnica = "Crochet",
                Precio = 12000,
                Estado = "Disponible",
                ImagenPrincipal = "~/Imagenes/OsoKroche.png"
            };

            return View(ejemplo);
        }

        // POST: Amigurumis/EliminarAmigurumi/5
        [HttpPost]
        public ActionResult EliminarAmigurumi(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("ObtenerLaListaDeAmigurumis");
            }
            catch
            {
                return View();
            }
        }
    }
}