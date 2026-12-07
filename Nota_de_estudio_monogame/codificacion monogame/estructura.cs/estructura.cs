// (archivo comentado: cada linea tiene una explicacion de lo que hace)
using System.Collections.Generic;              // LinkedList<T> y List<T>

namespace MascotaVirtual
{
    // ========================================================================
    // 2. ESTRUCTURAS
    // ========================================================================
    // Clase que agrupa las estructuras de datos del juego:
    // un arreglo, una matriz y una lista enlazada.
    public class Estructuras
    {
        // ARREGLO de strings con los nombres de las 4 acciones.
        // Posicion 0 = alimentar, 1 = jugar, 2 = asear, 3 = dormir
        public string[] acciones = { "alimentar", "jugar", "asear", "dormir" };

        // MATRIZ de enteros (int[,]) de 4 filas x 5 columnas.
        // Cada FILA es una accion (en el mismo orden que el arreglo acciones).
        // Cada COLUMNA es cuanto cambia una estadistica, en este orden:
        //   columna 0 = hambre, 1 = diversion, 2 = higiene, 3 = energia, 4 = salud
        // Ejemplo: fila 0 (alimentar) = hambre -30 (baja), salud +10
        public int[,] efectos = {
            { -30, 0,  0,   0,   10 },     // alimentar: baja hambre 30, sube salud 10
            {  10, 40, -10, -20,  5 },     // jugar: sube hambre 10, diversion +40, higiene -10, energia -20, salud +5
            {   0, 0,  50, -10,   5 },     // asear: higiene +50, energia -10, salud +5
            { -10, 0,  0,   50,  10 }      // dormir: hambre -10, energia +50, salud +10
        };

        // LISTA ENLAZADA de strings donde se va anotando cada accion que hace el jugador.
        // AddLast(x) agrega x al final de la lista.
        public LinkedList<string> logs = new LinkedList<string>();

        // LISTAS extra que usa Game1.HacerAccion (antes no existian y daba error de compilacion)
        public List<string> historial = new List<string>();   // historial de acciones hechas
        public List<string> eventos = new List<string>();     // eventos del juego
    }
}
