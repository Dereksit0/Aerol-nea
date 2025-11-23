using System.Collections.Generic;
using System.Linq;
using Common.Exceptions;
using Common.Generics;
using Pasajeros.Models;
using Vuelos.Services;

namespace Pasajeros.Services
{
    public class ReservacionService : IReservacionService
    {
        private readonly Dictionary<int, Reservacion> _reservas = new();
        private readonly IVueloService _vueloService;

        public ReservacionService(IVueloService vueloService)
        {
            _vueloService = vueloService;
        }

        // -------------------
        // CRUD de reservaciones
        // -------------------
        public Reservacion CrearReservacion(string numeroVuelo, Pasajero pasajero)
        {
            var vuelo = _vueloService.ObtenerVueloPorNumero(numeroVuelo)
                ?? throw new AeropuertoNoRegistradoException($"Vuelo {numeroVuelo} no encontrado.");

            // Validar duplicados
            var duplicada = _reservas.Values.Any(r =>
                r.NumeroVuelo == numeroVuelo &&
                r.PasajeroId == pasajero.Id &&
                r.Estado == EstadoReservacion.Activa);

            if (duplicada)
                throw new ReservacionDuplicadaException($"El pasajero {pasajero.Id} ya tiene reservación activa en el vuelo {numeroVuelo}.");

            if (!vuelo.TieneEspacios())
                throw new VueloLlenoException($"Vuelo {numeroVuelo} sin espacios.");

            var id = GenerarId();
            var reserva = new Reservacion(id, numeroVuelo, pasajero.Id);
            _reservas[id] = reserva;
            vuelo.AgregarReserva(id);
            return reserva;
        }

        public bool CancelarReservacion(int reservacionId)
        {
            if (_reservas.TryGetValue(reservacionId, out var r))
            {
                r.Cancelar();
                var vuelo = _vueloService.ObtenerVueloPorNumero(r.NumeroVuelo);
                vuelo?.CancelarReserva(reservacionId);
                return true;
            }
            return false;
        }

        public Reservacion? ObtenerReservacion(int reservacionId)
            => _reservas.TryGetValue(reservacionId, out var r) ? r : null;

        public IEnumerable<Reservacion> ReservacionesPorPasajero(int pasajeroId)
            => QueryUtils.Filtro(_reservas.Values, r => r.PasajeroId == pasajeroId);

        public IReadOnlyDictionary<int, Reservacion> Snapshot()
            => new Dictionary<int, Reservacion>(_reservas);

        private int GenerarId()
            => _reservas.Count == 0 ? 1 : _reservas.Keys.Max() + 1;

        // -------------------
        // REPORTES ADICIONALES
        // -------------------

        /// <summary>
        /// Reporte de pasajeros frecuentes ordenado por cantidad de reservaciones activas.
        /// </summary>
        public IEnumerable<(int pasajeroId, int totalReservas)> ReportePasajerosFrecuentes()
        {
            return _reservas.Values
                .Where(r => r.Estado == EstadoReservacion.Activa)
                .GroupBy(r => r.PasajeroId)
                .Select(g => (pasajeroId: g.Key, totalReservas: g.Count()))
                .OrderByDescending(x => x.totalReservas);
        }

        /// <summary>
        /// Reporte de cancelaciones por vuelo.
        /// </summary>
        public IEnumerable<(string numeroVuelo, int canceladas)> ReporteCancelacionesPorVuelo()
        {
            return _reservas.Values
                .Where(r => r.Estado == EstadoReservacion.Cancelada)
                .GroupBy(r => r.NumeroVuelo)
                .Select(g => (numeroVuelo: g.Key, canceladas: g.Count()))
                .OrderByDescending(x => x.canceladas);
        }
    }
}
