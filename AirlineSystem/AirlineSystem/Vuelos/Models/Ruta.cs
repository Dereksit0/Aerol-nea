using System;

namespace Vuelos.Models
{
    public class Ruta
    {
        public string Origen { get; }
        public string Destino { get; }
        public int DistanciaKm { get; }
        public TimeSpan DuracionEstimada { get; }

        public Ruta(string origen, string destino, int distanciaKm, TimeSpan duracion)
        {
            Origen = origen;
            Destino = destino;
            DistanciaKm = distanciaKm;
            DuracionEstimada = duracion;
        }

        public override string ToString() => $"{Origen}->{Destino} {DistanciaKm}km ~{DuracionEstimada}";
    }
}
