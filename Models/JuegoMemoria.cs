namespace JuegoMemoria.Models
{
    public class Partida
    {
        public int Movimientos { get; set; }
        public int ParesEncontrados { get; set; }
        public int TiempoSegundos { get; set; }
        public int Puntuacion { get; set; }
        public string Dificultad { get; set; } = "Facil";
    }

    public class Carta
    {
        public int Id { get; set; }
        public string Icono { get; set; } = string.Empty;
        public bool Volteada { get; set; }
        public bool Encontrada { get; set; }
    }

    public class EstadisticasViewModel
    {
        public int PartidasJugadas { get; set; }
        public int MejorPuntuacion { get; set; }
        public int TotalMovimientos { get; set; }
        public string TiempoPromedio { get; set; } = "0:00";
    }
}