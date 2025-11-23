namespace Vuelos.Models
{
    public class Aeropuerto
    {
        public string Codigo { get; }
        public string Nombre { get; }
        public string Ciudad { get; }
        public string Pais { get; }

        public Aeropuerto(string codigo, string nombre, string ciudad, string pais)
        {
            Codigo = codigo;
            Nombre = nombre;
            Ciudad = ciudad;
            Pais = pais;
        }

        public override string ToString() => $"{Codigo} - {Nombre} ({Ciudad}, {Pais})";
    }
}
