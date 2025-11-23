using System;
using System.Collections.Generic;
using System.Linq;
using Common.Exceptions;
using Common.Generics;
using Vuelos.Models;
using Vuelos.Rutas;

namespace Vuelos.Services
{
    public class VueloService : IVueloService
    {
        private readonly List<Aeropuerto> _aeropuertos = new();
        private readonly List<Ruta> _rutas = new();
        private readonly List<Vuelo> _vuelos = new();
        private readonly GrafoRutas _grafo = new();

        public void RegistrarAeropuerto(Aeropuerto a)
        {
            if (_aeropuertos.Any(x => x.Codigo == a.Codigo))
                throw new AeropuertoNoRegistradoException($"Aeropuerto {a.Codigo} ya existe (usa códigos únicos).");
            _aeropuertos.Add(a);
        }

        public void RegistrarRuta(Ruta r)
        {
            ValidarAeropuerto(r.Origen);
            ValidarAeropuerto(r.Destino);

            if (_rutas.Any(x => x.Origen == r.Origen && x.Destino == r.Destino))
                return; // Evitar duplicados

            _rutas.Add(r);
            _grafo.Conectar(r.Origen, r.Destino);
        }

        public void RegistrarVuelo(Vuelo v)
        {
            // Si la ruta no existe, la registramos automáticamente
            if (!_rutas.Any(x => x.Origen == v.Ruta.Origen && x.Destino == v.Ruta.Destino))
            {
                RegistrarRuta(v.Ruta);
            }

            _vuelos.Add(v);
        }

        /// <summary>
        /// Consulta disponibilidad de vuelos. 
        /// Si origen/destino son vacíos, se interpretan como "todos".
        /// </summary>
        public IEnumerable<Vuelo> Disponibilidad(string origen, string destino, DateTime? fecha = null)
        {
            IEnumerable<Vuelo> query = _vuelos;

            if (!string.IsNullOrWhiteSpace(origen))
            {
                ValidarAeropuerto(origen);
                query = query.Where(v => v.Ruta.Origen == origen);
            }

            if (!string.IsNullOrWhiteSpace(destino))
            {
                ValidarAeropuerto(destino);
                query = query.Where(v => v.Ruta.Destino == destino);
            }

            if (fecha.HasValue)
                query = query.Where(v => v.Salida.Date == fecha.Value.Date);

            return QueryUtils.Filtro(query, v => v.TieneEspacios());
        }

        public Vuelo? ObtenerVueloPorNumero(string numero)
            => QueryUtils.Buscar(_vuelos, v => v.Numero, numero);

        public Dictionary<string, List<Vuelo>> AgruparPorOrigen()
            => _vuelos.GroupBy(v => v.Ruta.Origen).ToDictionary(g => g.Key, g => g.ToList());

        public Dictionary<string, List<Vuelo>> AgruparPorDestino()
            => _vuelos.GroupBy(v => v.Ruta.Destino).ToDictionary(g => g.Key, g => g.ToList());

        private void ValidarAeropuerto(string codigo)
        {
            if (!_aeropuertos.Any(a => a.Codigo == codigo))
                throw new AeropuertoNoRegistradoException($"Aeropuerto {codigo} no registrado.");
        }

        public IEnumerable<string> BuscarItinerario(string origen, string destino)
        {
            if (string.IsNullOrWhiteSpace(origen) || string.IsNullOrWhiteSpace(destino))
                return Enumerable.Empty<string>();

            if (_grafo.ExisteConexionDirecta(origen, destino))
                return new[] { origen, destino };

            var visitados = new HashSet<string>();
            var cola = new Queue<List<string>>();
            cola.Enqueue(new List<string> { origen });

            while (cola.Count > 0)
            {
                var camino = cola.Dequeue();
                var ultimo = camino.Last();

                if (ultimo == destino)
                    return camino;

                if (!visitados.Contains(ultimo))
                {
                    visitados.Add(ultimo);
                    foreach (var vecino in _grafo.DestinosDesde(ultimo))
                    {
                        if (camino.Contains(vecino)) continue;
                        var nuevoCamino = new List<string>(camino) { vecino };
                        cola.Enqueue(nuevoCamino);
                    }
                }
            }

            return Enumerable.Empty<string>();
        }

        public IEnumerable<string> ObtenerOrígenesDisponibles()
            => _vuelos.Select(v => v.Ruta.Origen).Distinct();

        public IEnumerable<string> ObtenerDestinosDesde(string origen)
            => _vuelos.Where(v => v.Ruta.Origen == origen)
                      .Select(v => v.Ruta.Destino)
                      .Distinct();

        public IEnumerable<DateTime> ObtenerFechasDisponibles(string origen, string destino)
            => _vuelos.Where(v => v.Ruta.Origen == origen && v.Ruta.Destino == destino)
                      .Select(v => v.Salida.Date)
                      .Distinct();

        /// <summary>
        /// Genera vuelos de ejemplo aleatorios para pruebas.
        /// </summary>
        public void GenerarDatosEjemplo(int cantidad)
        {
            var random = new Random();
            var origenes = _aeropuertos.Select(a => a.Codigo).ToArray();
            var destinos = _aeropuertos.Select(a => a.Codigo).ToArray();

            for (int i = 1; i <= cantidad; i++)
            {
                var origen = origenes[random.Next(origenes.Length)];
                var destino = destinos[random.Next(destinos.Length)];
                var fecha = DateTime.Now.AddDays(random.Next(1, 60)).Date.AddHours(random.Next(6, 22));
                var distancia = random.Next(300, 3000);
                var duracion = TimeSpan.FromHours(random.Next(1, 5));

                RegistrarRuta(new Ruta(origen, destino, distancia, duracion));

                RegistrarVuelo(new Vuelo($"RND{i:D3}",
                    new Ruta(origen, destino, distancia, duracion),
                    fecha,
                    random.Next(1, 6)));
            }
        }
    }
}
