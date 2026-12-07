using System.Collections.Generic;

namespace MascotaVirtual
{
    public class Estructuras
    {
        public string[] acciones = { "alimentar", "jugar", "asear", "dormir" };

        public int[,] efectos = {
            { -30, 0,  0,   0,   10 },
            {  10, 40, -10, -20,  5 },
            {   0, 0,  50, -10,   5 },
            { -10, 0,  0,   50,  10 }
        };

        public LinkedList<string> logs = new LinkedList<string>();
    }
}
