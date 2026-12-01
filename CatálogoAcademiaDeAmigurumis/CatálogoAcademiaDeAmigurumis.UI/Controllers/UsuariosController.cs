using CatálogoAcademiaDeAmigurumis.Abstracciones.Modelos.Bitacora;
using CatálogoAcademiaDeAmigurumis.Abstracciones.Modelos.Usuario;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace CatálogoAcademiaDeAmigurumis.UI.Controllers
{
    public class UsuariosController : Controller
    {
        // GET: Usuarios/Login (HU-20 y HU-21)
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(FormCollection collection)
        {
            // TODO: Autenticar usuario y asignar sesión/rol
            return RedirectToAction("Index", "Home");
        }

        // GET: Usuarios/GestionarUsuarios (HU-22 - Administradora)
        public ActionResult GestionarUsuarios()
        {
            var usuarios = new List<UsuarioDto>()
            {
                new UsuarioDto { IdUsuario = 1, Nombre = "Jenny", PrimerApellido = "Mata", SegundoApellido = "Pérez", Correo = "jenny@krochebyjenny.cr", Telefono = "8888-1111", Rol = "Administradora", Estado = "Activo" },
                new UsuarioDto { IdUsuario = 2, Nombre = "María Fernanda", PrimerApellido = "Solís", SegundoApellido = "Gómez", Correo = "mfer@correo.com", Telefono = "8888-2222", Rol = "Estudiante", Estado = "Activo" },
                new UsuarioDto { IdUsuario = 3, Nombre = "Elena", PrimerApellido = "Vargas", SegundoApellido = "Mora", Correo = "elena@correo.com", Telefono = "8888-3333", Rol = "Docente", Estado = "Inactivo" }
            };

            return View(usuarios);
        }

        // GET: Usuarios/ConsultarBitacora (HU-23 - Auditoría)
        public ActionResult ConsultarBitacora()
        {
            var eventos = new List<BitacoraDto>()
            {
                new BitacoraDto { IdEvento = 1, FechaEvento = DateTime.Now.AddHours(-2), IdUsuario = 1, TipoEvento = "Aprobación Inscripción", Descripcion = "Aprobada solicitud KRO-20260102 tras verificar pago en CRC." },
                new BitacoraDto { IdEvento = 2, FechaEvento = DateTime.Now.AddHours(-1), IdUsuario = 1, TipoEvento = "Actualización Catálogo", Descripcion = "Modificado precio de Conejo Rosa de ₡10,000 a ₡12,000." },
                new BitacoraDto { IdEvento = 3, FechaEvento = DateTime.Now.AddMinutes(-15), IdUsuario = 2, TipoEvento = "Solicitud Inscripción", Descripcion = "Nueva solicitud registrada para Iniciación al Amigurumi." }
            };

            return View(eventos);
        }
    }
}
