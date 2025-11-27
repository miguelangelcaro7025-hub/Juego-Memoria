using Microsoft.AspNetCore.Mvc;
using JuegoMemoria.Models;

namespace JuegoMemoria.Controllers
{
    public class JuegoController : Controller
    {
        private static List<Partida> historial = new List<Partida>();

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult GuardarPartida([FromBody] Partida partida)
        {
            historial.Add(partida);
            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult ObtenerEstadisticas()
        {
            var estadisticas = new EstadisticasViewModel
            {
                PartidasJugadas = historial.Count,
                MejorPuntuacion = historial.Any() ? historial.Max(p => p.Puntuacion) : 0,
                TotalMovimientos = historial.Sum(p => p.Movimientos),
                TiempoPromedio = historial.Any()
                    ? TimeSpan.FromSeconds(historial.Average(p => p.TiempoSegundos)).ToString(@"m\:ss")
                    : "0:00"
            };
            return Json(estadisticas);
        }

        [HttpPost]
        public IActionResult ReiniciarEstadisticas()
        {
            historial.Clear();
            return Json(new { success = true });
        }
    }
}