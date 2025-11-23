using System.Collections.Generic;
using Pasajeros.Models;

namespace Pasajeros.Services
{
    public interface IReservacionService
    {
        Reservacion CrearReservacion(string numeroVuelo, Pasajero pasajero);
        bool CancelarReservacion(int reservacionId);
        Reservacion? ObtenerReservacion(int reservacionId);
        IEnumerable<Reservacion> ReservacionesPorPasajero(int pasajeroId);
        IReadOnlyDictionary<int, Reservacion> Snapshot();
    }
}
