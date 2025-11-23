using System;
using System.Collections.Generic;
using Vuelos.Models;

namespace Vuelos.Services
{
    public interface IVueloService
    {
        void RegistrarAeropuerto(Aeropuerto aeropuerto);
        void RegistrarRuta(Ruta ruta);
        void RegistrarVuelo(Vuelo vuelo);

        IEnumerable<Vuelo> Disponibilidad(string origen, string destino, DateTime? fecha = null);
        Vuelo? ObtenerVueloPorNumero(string numero);

        Dictionary<string, List<Vuelo>> AgruparPorOrigen();
        Dictionary<string, List<Vuelo>> AgruparPorDestino();

        IEnumerable<string> BuscarItinerario(string origen, string destino);

        // ✅ Métodos para interacción guiada
        IEnumerable<string> ObtenerOrígenesDisponibles();
        IEnumerable<string> ObtenerDestinosDesde(string origen);
        IEnumerable<DateTime> ObtenerFechasDisponibles(string origen, string destino);
    }
}
