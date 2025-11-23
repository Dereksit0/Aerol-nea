using System;
using System.Collections.Generic;
using Common.Exceptions;

namespace Vuelos.Models
{
    public class Vuelo
    {
        public string Numero { get; }
        public Ruta Ruta { get; }
        public DateTime Salida { get; }
        public int Capacidad { get; }

        private readonly List<int> _reservacionesActivas = new();
        public IReadOnlyList<int> ReservacionesActivas => _reservacionesActivas;

        public Vuelo(string numero, Ruta ruta, DateTime salida, int capacidad)
        {
            Numero = numero;
            Ruta = ruta;
            Salida = salida;
            Capacidad = capacidad;

            if (salida <= DateTime.Now)
                throw new FechaInvalidaException("La fecha/hora del vuelo debe ser futura.");
        }

        public bool TieneEspacios() => _reservacionesActivas.Count < Capacidad;

        public void AgregarReserva(int reservacionId)
        {
            if (!TieneEspacios())
                throw new VueloLlenoException($"Vuelo {Numero} está lleno.");
            _reservacionesActivas.Add(reservacionId);
        }

        public void CancelarReserva(int reservacionId)
            => _reservacionesActivas.Remove(reservacionId);

        public override string ToString()
            => $"{Numero} {Ruta.Origen}->{Ruta.Destino} {Salida:yyyy-MM-dd HH:mm} Cap:{Capacidad}";
    }
}
