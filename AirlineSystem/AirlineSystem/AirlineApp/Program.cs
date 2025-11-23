using System;
using System.Linq;
using Common.Exceptions;
using Pasajeros.Models;
using Pasajeros.Services;
using Vuelos.Models;
using Vuelos.Services;

class Program
{
    static void Main()
    {
        var vueloService = new VueloService();
        var reservacionService = new ReservacionService(vueloService);

        InicializarDatos(vueloService);

        bool salir = false;
        while (!salir)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n=== Sistema de Aerolínea ===");
            Console.ResetColor();
            Console.WriteLine("1. Consultar disponibilidad de vuelos");
            Console.WriteLine("2. Registrar nueva reservación");
            Console.WriteLine("3. Cancelar reservación");
            Console.WriteLine("4. Reporte de ocupación por ruta/fecha");
            Console.WriteLine("5. Mostrar conexiones entre aeropuertos");
            Console.WriteLine("6. Buscar itinerario multi-tramo");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");

            var opcion = Console.ReadLine();
            switch (opcion)
            {
                case "1": ConsultarDisponibilidad(vueloService); break;
                case "2": RegistrarReservacion(vueloService, reservacionService); break;
                case "3": CancelarReservacion(reservacionService); break;
                case "4": ReporteOcupacion(vueloService, reservacionService); break;
                case "5": MostrarConexiones(vueloService); break;
                case "6": BuscarItinerario(vueloService); break;
                case "0": salir = true; break;
                default: Console.WriteLine("Opción inválida."); break;
            }
        }
    }

    // --- Funciones interactivas ---
    static void ConsultarDisponibilidad(IVueloService servicio)
    {
        Console.WriteLine("\n--- Orígenes disponibles ---");
        var origenes = servicio.ObtenerOrígenesDisponibles().ToList();
        for (int i = 0; i < origenes.Count; i++)
            Console.WriteLine($"{i + 1}. {origenes[i]}");

        Console.Write("Seleccione origen: ");
        if (!int.TryParse(Console.ReadLine(), out int idxOrigen) || idxOrigen < 1 || idxOrigen > origenes.Count)
        {
            Console.WriteLine("Opción inválida.");
            return;
        }
        var origen = origenes[idxOrigen - 1];

        Console.WriteLine($"\n--- Destinos desde {origen} ---");
        var destinos = servicio.ObtenerDestinosDesde(origen).ToList();
        for (int i = 0; i < destinos.Count; i++)
            Console.WriteLine($"{i + 1}. {destinos[i]}");

        Console.Write("Seleccione destino: ");
        if (!int.TryParse(Console.ReadLine(), out int idxDestino) || idxDestino < 1 || idxDestino > destinos.Count)
        {
            Console.WriteLine("Opción inválida.");
            return;
        }
        var destino = destinos[idxDestino - 1];

        Console.WriteLine($"\n--- Fechas disponibles para {origen} → {destino} ---");
        var fechas = servicio.ObtenerFechasDisponibles(origen, destino).Distinct().OrderBy(f => f).ToList();
        for (int i = 0; i < fechas.Count; i++)
            Console.WriteLine($"{i + 1}. {fechas[i]:yyyy-MM-dd}");

        Console.Write("Seleccione fecha: ");
        if (!int.TryParse(Console.ReadLine(), out int idxFecha) || idxFecha < 1 || idxFecha > fechas.Count)
        {
            Console.WriteLine("Opción inválida.");
            return;
        }
        var fecha = fechas[idxFecha - 1];

        Console.WriteLine($"\nVuelos disponibles {origen} → {destino} el {fecha:yyyy-MM-dd}:");
        var disponibles = servicio.Disponibilidad(origen, destino, fecha);
        if (!disponibles.Any()) Console.WriteLine("No hay vuelos disponibles.");
        else foreach (var v in disponibles) Console.WriteLine(v);
    }

    static int contadorPasajeros = 1; // ID automático

    static void RegistrarReservacion(IVueloService vueloService, IReservacionService reservacionService)
    {
        Console.WriteLine("\n--- Vuelos disponibles ---");
        var vuelos = vueloService.AgruparPorOrigen()
            .SelectMany(kv => kv.Value)
            .Where(v => v.TieneEspacios())
            .OrderBy(v => v.Salida)
            .ToList();

        if (!vuelos.Any())
        {
            Console.WriteLine("No hay vuelos con espacios disponibles.");
            return;
        }

        for (int i = 0; i < vuelos.Count; i++)
            Console.WriteLine($"{i + 1}. {vuelos[i].Numero} | {vuelos[i].Ruta.Origen} → {vuelos[i].Ruta.Destino} | {vuelos[i].Salida:yyyy-MM-dd HH:mm} | Capacidad: {vuelos[i].Capacidad}");

        Console.Write("Seleccione vuelo: ");
        if (!int.TryParse(Console.ReadLine(), out int idxVuelo) || idxVuelo < 1 || idxVuelo > vuelos.Count)
        {
            Console.WriteLine("Opción inválida.");
            return;
        }
        var vueloSeleccionado = vuelos[idxVuelo - 1];

        // Datos del pasajero
        int id = contadorPasajeros++;
        Console.Write("Nombre(s): ");
        var nombres = Console.ReadLine();
        Console.Write("Apellidos: ");
        var apellidos = Console.ReadLine();

        // Tipos de documento disponibles
        string[] tiposDocumento = { "INE", "Pasaporte", "Licencia de conducir", "Cédula profesional" };
        Console.WriteLine("\n--- Tipos de documento disponibles ---");
        for (int i = 0; i < tiposDocumento.Length; i++)
            Console.WriteLine($"{i + 1}. {tiposDocumento[i]}");

        Console.Write("Seleccione tipo de documento: ");
        if (!int.TryParse(Console.ReadLine(), out int idxDoc) || idxDoc < 1 || idxDoc > tiposDocumento.Length)
        {
            Console.WriteLine("Opción inválida.");
            return;
        }
        var tipoDoc = tiposDocumento[idxDoc - 1];

        // Solicitar número exactamente UNA vez
        Console.Write("Número de documento: ");
        var numeroDoc = Console.ReadLine();

        Console.Write("Número celular: ");
        var celular = Console.ReadLine();

        Console.Write("Correo electrónico: ");
        var email = Console.ReadLine();

        // Construir pasajero con campos separados (sin re-pedir documento)
        var pasajero = new Pasajero(id, $"{nombres} {apellidos}", tipoDoc, numeroDoc, email!)
        {
            Celular = celular
        };

        try
        {
            var reserva = reservacionService.CrearReservacion(vueloSeleccionado.Numero, pasajero);
            Console.WriteLine($"Reservación creada: {reserva.Id} para vuelo {reserva.NumeroVuelo}");
            Console.WriteLine($"Pasajero: {pasajero.NombreCompleto} | {pasajero.TipoDocumento} {pasajero.NumeroDocumento}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }


    static void CancelarReservacion(IReservacionService reservacionService)
    {
        Console.WriteLine("\n--- Reservaciones activas ---");
        var activas = reservacionService.Snapshot().Values
            .Where(r => r.Estado == EstadoReservacion.Activa)
            .ToList();

        if (!activas.Any())
        {
            Console.WriteLine("No hay reservaciones activas.");
            return;
        }

        for (int i = 0; i < activas.Count; i++)
            Console.WriteLine($"{i + 1}. ID {activas[i].Id} - Vuelo {activas[i].NumeroVuelo}");

        Console.Write("Seleccione reservación a cancelar: ");
        if (!int.TryParse(Console.ReadLine(), out int idx) || idx < 1 || idx > activas.Count)
        {
            Console.WriteLine("Opción inválida.");
            return;
        }

        var seleccionada = activas[idx - 1];
        if (reservacionService.CancelarReservacion(seleccionada.Id))
            Console.WriteLine("Reservación cancelada.");
        else
            Console.WriteLine("Error al cancelar.");
    }


    static void ReporteOcupacion(IVueloService vueloService, IReservacionService reservacionService)
    {
        Console.WriteLine("\n--- Fechas disponibles ---");
        var fechas = vueloService.AgruparPorOrigen()
            .SelectMany(kv => kv.Value)
            .Select(v => v.Salida.Date)
            .Distinct()
            .OrderBy(f => f)
            .ToList();

        for (int i = 0; i < fechas.Count; i++)
            Console.WriteLine($"{i + 1}. {fechas[i]:yyyy-MM-dd}");

        Console.Write("Seleccione fecha: ");
        if (!int.TryParse(Console.ReadLine(), out int idxFecha) || idxFecha < 1 || idxFecha > fechas.Count)
        {
            Console.WriteLine("Opción inválida.");
            return;
        }
        var fecha = fechas[idxFecha - 1];

        Console.WriteLine($"\nReporte de ocupación para {fecha:yyyy-MM-dd}");
        var vuelos = vueloService.Disponibilidad("", "", fecha);
        foreach (var v in vuelos)
        {
            var reservas = reservacionService.Snapshot().Values
                .Count(r => r.NumeroVuelo == v.Numero && r.Estado == EstadoReservacion.Activa);
            var porcentaje = (double)reservas / v.Capacidad * 100;
            Console.WriteLine($"{v.Numero}: {reservas}/{v.Capacidad} ({porcentaje:F1}%)");
        }
    }


    static void MostrarConexiones(IVueloService vueloService)
    {
        Console.WriteLine("\n--- Aeropuertos con conexiones ---");
        var conexiones = vueloService.AgruparPorOrigen();
        foreach (var kv in conexiones)
        {
            Console.WriteLine($"{kv.Key} -> {string.Join(", ", kv.Value.Select(v => v.Ruta.Destino))}");
        }
    }


    static void BuscarItinerario(IVueloService vueloService)
    {
        Console.WriteLine("\n--- Orígenes disponibles ---");
        var origenes = vueloService.ObtenerOrígenesDisponibles().ToList();
        for (int i = 0; i < origenes.Count; i++)
            Console.WriteLine($"{i + 1}. {origenes[i]}");

        Console.Write("Seleccione origen: ");
        if (!int.TryParse(Console.ReadLine(), out int idxOrigen) || idxOrigen < 1 || idxOrigen > origenes.Count)
        {
            Console.WriteLine("Opción inválida.");
            return;
        }
        var origen = origenes[idxOrigen - 1];

        Console.WriteLine("\n--- Destinos disponibles ---");
        var destinos = vueloService.ObtenerDestinosDesde(origen).ToList();
        for (int i = 0; i < destinos.Count; i++)
            Console.WriteLine($"{i + 1}. {destinos[i]}");

        Console.Write("Seleccione destino: ");
        if (!int.TryParse(Console.ReadLine(), out int idxDestino) || idxDestino < 1 || idxDestino > destinos.Count)
        {
            Console.WriteLine("Opción inválida.");
            return;
        }
        var destino = destinos[idxDestino - 1];

        var rutas = vueloService.BuscarItinerario(origen, destino);
        if (!rutas.Any()) Console.WriteLine("No se encontró itinerario.");
        else Console.WriteLine($"✈️ Itinerario sugerido: {string.Join(" -> ", rutas)}");
    }


    // --- Inicialización de datos ---
    static void InicializarDatos(IVueloService servicio)
    {
        servicio.RegistrarAeropuerto(new Aeropuerto("MEX", "CDMX Intl", "Ciudad de México", "México"));
        servicio.RegistrarAeropuerto(new Aeropuerto("GDL", "Guadalajara Intl", "Guadalajara", "México"));
        servicio.RegistrarAeropuerto(new Aeropuerto("CUN", "Cancún Intl", "Cancún", "México"));
        servicio.RegistrarAeropuerto(new Aeropuerto("MTY", "Monterrey Intl", "Monterrey", "México"));
        servicio.RegistrarAeropuerto(new Aeropuerto("TIJ", "Tijuana Intl", "Tijuana", "México"));
        servicio.RegistrarAeropuerto(new Aeropuerto("QRO", "Querétaro Intl", "Querétaro", "México"));
        servicio.RegistrarAeropuerto(new Aeropuerto("PVR", "Puerto Vallarta Intl", "Puerto Vallarta", "México"));
        servicio.RegistrarAeropuerto(new Aeropuerto("BJX", "León Intl", "León", "México"));
        servicio.RegistrarAeropuerto(new Aeropuerto("VER", "Veracruz Intl", "Veracruz", "México"));


        servicio.RegistrarRuta(new Ruta("MEX", "GDL", 460, TimeSpan.FromHours(1.1)));
        servicio.RegistrarRuta(new Ruta("MEX", "CUN", 1280, TimeSpan.FromHours(2.0)));
        servicio.RegistrarRuta(new Ruta("MEX", "MTY", 900, TimeSpan.FromHours(1.5)));
        servicio.RegistrarRuta(new Ruta("MEX", "TIJ", 2300, TimeSpan.FromHours(3.5)));
        servicio.RegistrarRuta(new Ruta("GDL", "CUN", 1700, TimeSpan.FromHours(2.5)));
        servicio.RegistrarRuta(new Ruta("GDL", "PVR", 300, TimeSpan.FromHours(0.8)));
        servicio.RegistrarRuta(new Ruta("MTY", "BJX", 700, TimeSpan.FromHours(1.2)));
        servicio.RegistrarRuta(new Ruta("TIJ", "CUN", 2800, TimeSpan.FromHours(4.0)));
        servicio.RegistrarRuta(new Ruta("QRO", "VER", 500, TimeSpan.FromHours(1.0)));


        servicio.RegistrarVuelo(new Vuelo("SM101", new Ruta("MEX", "GDL", 460, TimeSpan.FromHours(1.1)), DateTime.Now.AddDays(1).Date.AddHours(9), 2));
        servicio.RegistrarVuelo(new Vuelo("SM202", new Ruta("MEX", "CUN", 1280, TimeSpan.FromHours(2.0)), DateTime.Now.AddDays(2).Date.AddHours(10), 1));
        servicio.RegistrarVuelo(new Vuelo("SM303", new Ruta("GDL", "CUN", 1700, TimeSpan.FromHours(2.5)), DateTime.Now.AddDays(3).Date.AddHours(8), 3));
        servicio.RegistrarVuelo(new Vuelo("SM404", new Ruta("MEX", "MTY", 900, TimeSpan.FromHours(1.5)), DateTime.Now.AddDays(4).Date.AddHours(7), 4));
        servicio.RegistrarVuelo(new Vuelo("SM505", new Ruta("MEX", "TIJ", 2300, TimeSpan.FromHours(3.5)), DateTime.Now.AddDays(5).Date.AddHours(6), 2));
        servicio.RegistrarVuelo(new Vuelo("SM606", new Ruta("GDL", "PVR", 300, TimeSpan.FromHours(0.8)), DateTime.Now.AddDays(6).Date.AddHours(11), 3));
        servicio.RegistrarVuelo(new Vuelo("SM707", new Ruta("MTY", "BJX", 700, TimeSpan.FromHours(1.2)), DateTime.Now.AddDays(7).Date.AddHours(12), 2));
        servicio.RegistrarVuelo(new Vuelo("SM808", new Ruta("TIJ", "CUN", 2800, TimeSpan.FromHours(4.0)), DateTime.Now.AddDays(8).Date.AddHours(13), 1));
        servicio.RegistrarVuelo(new Vuelo("SM909", new Ruta("QRO", "VER", 500, TimeSpan.FromHours(1.0)), DateTime.Now.AddDays(9).Date.AddHours(14), 2));


        // --- Vuelos recurrentes diarios (MEX → GDL por 30 días) ---
        for (int i = 1; i <= 30; i++)
        {
            servicio.RegistrarVuelo(new Vuelo($"MXGDL{i:D3}",
                new Ruta("MEX", "GDL", 460, TimeSpan.FromHours(1.1)),
                DateTime.Now.AddDays(i).Date.AddHours(9),
                3));
        }

        // --- Vuelos con múltiples horarios (MEX → CUN por 15 días) ---
        for (int i = 1; i <= 15; i++)
        {
            servicio.RegistrarVuelo(new Vuelo($"MXCUN{i:D3}",
                new Ruta("MEX", "CUN", 1280, TimeSpan.FromHours(2.0)),
                DateTime.Now.AddDays(i).Date.AddHours(8),
                2));

            servicio.RegistrarVuelo(new Vuelo($"MXCUN{i:D3}B",
                new Ruta("MEX", "CUN", 1280, TimeSpan.FromHours(2.0)),
                DateTime.Now.AddDays(i).Date.AddHours(15),
                4));
        }

        // --- Vuelos semanales (TIJ → CUN por 8 semanas) ---
        for (int i = 1; i <= 8; i++)
        {
            servicio.RegistrarVuelo(new Vuelo($"TIJCUN{i:D2}",
                new Ruta("TIJ", "CUN", 2800, TimeSpan.FromHours(4.0)),
                DateTime.Now.AddDays(i * 7).Date.AddHours(10),
                5));
        }

        // --- Vuelos aleatorios para variedad ---
        var random = new Random();
        string[] origenes = { "MEX", "GDL", "MTY" };
        string[] destinos = { "CUN", "TIJ", "PVR" };

        for (int i = 1; i <= 20; i++)
        {
            var origen = origenes[random.Next(origenes.Length)];
            var destino = destinos[random.Next(destinos.Length)];
            var fecha = DateTime.Now.AddDays(random.Next(1, 60)).Date.AddHours(random.Next(6, 22));

            servicio.RegistrarVuelo(new Vuelo($"RND{i:D3}",
                new Ruta(origen, destino, random.Next(300, 3000), TimeSpan.FromHours(random.Next(1, 5))),
                fecha,
                random.Next(1, 6)));
        }


    }


}
