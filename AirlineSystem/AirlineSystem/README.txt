# ✈️ Sistema Integral de Reservas Aéreas

Este proyecto simula la lógica interna de una aerolínea, permitiendo registrar vuelos, consultar disponibilidad, gestionar
pasajeros, rutas y reservaciones. Está desarrollado en C# con una arquitectura modular distribuida en ensamblados.

---

## 🚀 Ejecución del Proyecto

1. Clona el repositorio o descarga los archivos.
2. Abre el proyecto en Visual Studio o tu entorno C# preferido.
3. Compila la solución.
4. Ejecuta el archivo `Program.cs` desde consola.

---

## 🧠 Funcionalidades Principales

- Registrar aeropuertos, rutas y vuelos
- Consultar disponibilidad por origen, destino y fecha
- Registrar reservaciones con datos reales del pasajero
- Cancelar reservaciones activas
- Reporte de ocupación por ruta y fecha
- Mostrar conexiones entre aeropuertos
- Buscar itinerarios multi-tramo con grafo BFS

---

## 🧰 Tecnologías y Estructuras Usadas

- C# con .NET
- Listas, diccionarios, colas, grafos
- Genéricos (`QueryUtils.Filtro<T>`, `Buscar<T>`)
- Excepciones personalizadas (`VueloLlenoException`, `ReservacionDuplicadaException`, etc.)
- Ensamblados independientes (`Vuelos.dll`, `Pasajeros.dll`)
- Menú interactivo en consola con colores e íconos

---

## ✅ Criterios de Evaluación Cubiertos

- ✔️ Estructura de carpetas profesional
- ✔️ Código modular, claro y comentado
- ✔️ Uso avanzado de colecciones y genéricos
- ✔️ Manejo robusto de excepciones
- ✔️ Flujo realista de reservación
- ✔️ Creatividad en reportes e interacción
- ✔️ Entrega limpia y profesional

---

## 👤 Autor

**Derek**  
**Ilan**
**Eduardo**
Arquitecto de sistemas, director creativo y planificador psicopedagógico.  
Especializado en diseño modular, interacción guiada y storytelling técnico.

---

## 📄 Licencia

Este proyecto es de uso académico y demostrativo.  
Puedes modificarlo para fines educativos o personales.


