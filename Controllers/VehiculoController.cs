using examenIIppi.Models;
using Microsoft.AspNetCore.Mvc;

namespace examenIIppi.Controllers
{
    public class VehiculoController : Controller
    {
        private static List<Vehiculo> _vehiculos = new List<Vehiculo>
        {
            new Vehiculo
            {
                Id = 1,
                Marca = "Toyota",
                Modelo = "Corolla",
                Anio = 2024,
                Precio = 98500.00m,
                TipoVehiculo = "SUV",
                FotografiaUrl = "https://images.unsplash.com/photo-1590362891991-f776e747a588?q=80&w=800",
                Disponible = true
            },
            new Vehiculo
            {
                Id = 2,
                Marca = "Ford",
                Modelo = "Mustang",
                Anio = 2023,
                Precio = 155000.00m,
                TipoVehiculo = "Deportivo",
                FotografiaUrl = "https://images.unsplash.com/photo-1584345604476-8ec5e12e42dd?q=80&w=800",
                Disponible = true
            },
            new Vehiculo
            {
                Id = 3,
                Marca = "Honda",
                Modelo = "Civic",
                Anio = 2024,
                Precio = 227200.00m,
                TipoVehiculo = "Sedán",
                FotografiaUrl = "https://images.unsplash.com/photo-1606152421802-db97b9c7a11b?q=80&w=800",
                Disponible = false
            }
        };

        
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.NombreEmpresa = "Autos Tecnológicos S.A.";
            ViewBag.Slogan = "Innovación, tecnología y seguridad sobre ruedas";
            ViewData["AnioFundacion"] = 2015;
            ViewData["TotalInventario"] = _vehiculos.Count;
            ViewData["VehiculosDisponibles"] = _vehiculos.Count(v => v.Disponible);

            return View();
        }

        
        [HttpGet]
        public IActionResult Inventario()
        {
            
            ViewData["TituloPagina"] = "Inventario General de Vehículos";
            ViewBag.Subtitulo = "Gestión centralizada y control de disponibilidad de la flota";

          
            return View(_vehiculos);
        }

        
        [HttpGet]
        public IActionResult Galeria()
        {
           
            ViewData["TituloPagina"] = "Catálogo Visual de Galería";
            ViewBag.MensajePromocional = "Explore nuestros modelos disponibles con entrega inmediata.";

            
            return View(_vehiculos);
        }

       
        [HttpGet]
        public IActionResult Crear()
        {
            ViewData["TituloPagina"] = "Registrar Nuevo Vehículo";
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Vehiculo vehiculo)
        {
            if (ModelState.IsValid)
            {
                
                vehiculo.Id = _vehiculos.Any() ? _vehiculos.Max(v => v.Id) + 1 : 1;
                _vehiculos.Add(vehiculo);

                
                TempData["MensajeExito"] = $"¡El vehículo {vehiculo.Marca} {vehiculo.Modelo} se ha registrado correctamente!";

                return RedirectToAction(nameof(Inventario));
            }

            ViewData["TituloPagina"] = "Registrar Nuevo Vehículo";
            ViewData["MensajeError"] = "Por favor, corrija los errores en el formulario.";
            return View(vehiculo);
        }
    }
}