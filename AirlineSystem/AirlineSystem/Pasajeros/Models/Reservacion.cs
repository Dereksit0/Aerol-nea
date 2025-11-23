using System;

namespace Pasajeros.Models
{
    public class Reservacion
    {
        public int Id { get; }
        public string NumeroVuelo { get; }
        public int PasajeroId { get; }
        public DateTime Creada { get; } = DateTime.Now;
        public EstadoReservacion Estado { get; private set; } = EstadoReservacion.Activa;

        public Reservacion(int id, string numeroVuelo, int pasajeroId)
        {
            Id = id;
            NumeroVuelo = numeroVuelo;
            PasajeroId = pasajeroId;
        }

        public void Cancelar() => Estado = EstadoReservacion.Cancelada;
    }
}
