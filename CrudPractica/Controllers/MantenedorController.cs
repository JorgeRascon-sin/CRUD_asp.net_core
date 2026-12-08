using Microsoft.AspNetCore.Mvc;
using CrudPractica.Datos;
using CrudPractica.Models;
using System.Runtime.InteropServices;

namespace CrudPractica.Controllers
{
    public class MantenedorController : Controller
    {

        contactoDatos _contactoDatos = new contactoDatos();
        public IActionResult listar()
        {

            //la lista mostrarar una lista de contactos
            var olista = _contactoDatos.listar();
            return View(olista);
        }

        public IActionResult guardar()
        {
            //metodo solo devuelve la vista
            return View();
        }

        [HttpPost]
        public IActionResult guardar(contactoModel ocontacto)
        {
            //metodo recibe el objeto para guardarlo en la bd 
            var respuesta = _contactoDatos.guardar(ocontacto);

            if(respuesta)
                return RedirectToAction("listar");
            else
                return View();
        }

        public IActionResult actualizar(int id)
        {
            // Busca el contacto en tu lista para llenar los campos del formulario
            var ocontacto = _contactoDatos.listar().FirstOrDefault(c => c.id == id);
            return View(ocontacto);
        }

        [HttpPost]
        public IActionResult actualizar(contactoModel ocontacto)
        {
            //metodo recibe el objeto para guardarlo en la bd
            var respuesta = _contactoDatos.actualizar(ocontacto);

            if (respuesta)
                return RedirectToAction("listar");
            else
                return View(ocontacto);
        }

        public IActionResult eliminar(int id)
        {
            // Busca el contacto para mostrar su nombre en la confirmación
            var ocontacto = _contactoDatos.listar().FirstOrDefault(c => c.id == id);
            return View(ocontacto);
        }

        [HttpPost]
        public IActionResult eliminar(contactoModel ocontacto)
        {
            var respuesta = _contactoDatos.eliminar(ocontacto.id);

            if (respuesta)
                return RedirectToAction("listar");
            else
                return View(ocontacto);
        }
    }
}
