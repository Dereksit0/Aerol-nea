using System.Collections.Generic;
using System.Linq;

namespace Vuelos.Rutas
{
    public class GrafoRutas
    {
        private readonly Dictionary<string, HashSet<string>> _conexiones = new();

        public void Conectar(string origen, string destino)
        {
            if (!_conexiones.ContainsKey(origen))
                _conexiones[origen] = new HashSet<string>();
            _conexiones[origen].Add(destino);
        }

        public bool ExisteConexionDirecta(string origen, string destino)
            => _conexiones.ContainsKey(origen) && _conexiones[origen].Contains(destino);

        public IEnumerable<string> DestinosDesde(string origen)
            => _conexiones.TryGetValue(origen, out var set) ? set : Enumerable.Empty<string>();

        public IReadOnlyDictionary<string, HashSet<string>> Snapshot()
            => _conexiones;
    }
}
