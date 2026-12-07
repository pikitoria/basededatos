// ============================================================================
// MASCOTA VIRTUAL - TODO EL CODIGO EN UN SOLO ARCHIVO, COMENTADO LINEA POR LINEA
// ============================================================================
// Este archivo junta los .cs del proyecto (Mascota, Estructuras, Algoritmos,
// Guardado, Visual, Movimiento y Game1) sin cambiar el codigo original,
// solo agregandole comentarios que explican que hace cada cosa.
//
// Orden del archivo:
//   1. Mascota     -> los datos y el estado de la mascota (struct)
//   2. Estructuras -> arreglos, matriz y lista enlazada con los datos del juego
//   3. Algoritmos  -> busquedas, ordenamientos y recursividad
//   4. Guardado    -> todo lo que habla con MySQL y con el archivo de texto
//   5. Visual      -> dibuja la mascota "de cuadrados", las barras y el fondo
//   6. Movimiento  -> mueve al perrito con el teclado y dibuja sus imagenes
//   7. Game1       -> la clase principal de MonoGame que une todo
// ============================================================================

// ---------------------------------------------------------------------------
// USINGS: le dicen a C# de que librerias vamos a usar clases
// ---------------------------------------------------------------------------
using System;                                  // clases basicas: Math, Console, DateTime, Convert
using System.Collections.Generic;              // listas genericas: LinkedList<T>
using System.IO;                               // leer y escribir archivos: StreamWriter
using Microsoft.Xna.Framework;                 // cosas base de MonoGame: Game, Color, Rectangle, Vector2, Point, GameTime
using Microsoft.Xna.Framework.Content;         // ContentManager: carga imagenes y fuentes desde la carpeta Content
using Microsoft.Xna.Framework.Graphics;        // graficos: SpriteBatch, Texture2D, SpriteFont, GraphicsDeviceManager
using Microsoft.Xna.Framework.Input;           // entrada: Keyboard, Mouse, Keys
using MySqlConnector;                          // conexion con MySQL: MySqlConnection, MySqlCommand, MySqlDataReader

// namespace = "carpeta logica" donde viven todas las clases del proyecto
namespace MascotaVirtual
{
    // ========================================================================
    // 1. MASCOTA
    // ========================================================================
    // struct = tipo por valor (parecido a una clase pero mas liviano).
    // Guarda todo lo que le pasa a la mascota: nombre y sus 5 estadisticas.
    public struct Mascota
    {
        public string nombre;                  // nombre de la mascota (ej: "firulais")

        // 5 estadisticas, todas enteros de 0 a 100 (el limite lo pone Limitar)
        // hambre: mientras MAS alto, MAS hambre tiene (100 = muerto de hambre)
        // diversion: mientras mas alto, mas contento esta
        // higiene: mientras mas alto, mas limpio esta
        // energia: mientras mas alto, mas descansado esta
        // salud: si llega a 0 la mascota muere
        public int hambre, diversion, higiene, energia, salud;

        // Constructor: se ejecuta al crear una mascota nueva: new Mascota("firulais")
        // Recibe el nombre en la variable "n"
        public Mascota(string n)
        {
            nombre = n;                        // guarda el nombre recibido
            hambre = 50; diversion = 50;       // empieza con hambre y diversion a la mitad
            higiene = 50; energia = 50; salud = 80;   // higiene y energia a la mitad, salud en 80
        }

        // Limitar: evita que las estadisticas se salgan del rango 0..100
        // Math.Clamp(valor, minimo, maximo) devuelve el valor "recortado" a ese rango
        public void Limitar()
        {
            hambre = Math.Clamp(hambre, 0, 100);         // hambre siempre entre 0 y 100
            diversion = Math.Clamp(diversion, 0, 100);   // diversion siempre entre 0 y 100
            higiene = Math.Clamp(higiene, 0, 100);       // higiene siempre entre 0 y 100
            energia = Math.Clamp(energia, 0, 100);       // energia siempre entre 0 y 100
            salud = Math.Clamp(salud, 0, 100);           // salud siempre entre 0 y 100
        }

        // Estado: devuelve una palabra que resume como esta la mascota.
        // El ORDEN de los if importa: el primero que se cumple gana y hace return.
        public string Estado()
        {
            if (salud <= 0) return "muerto";             // sin salud = muerto (el mas importante)
            if (salud < 30) return "enfermo";            // salud muy baja
            if (diversion < 30) return "triste";         // poca diversion
            if (hambre > 80) return "hambriento";        // mucha hambre (ojo: hambre alta es malo)
            if (higiene < 30) return "sucio";            // poca higiene
            if (energia < 30) return "cansado";          // poca energia
            return "feliz";                              // si nada anterior se cumplio, esta feliz
        }
    }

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
    }

    // ========================================================================
    // 3. ALGORITMOS
    // ========================================================================
    // Clase con algoritmos clasicos de busqueda, ordenamiento y recursividad.
    public class Algoritmos
    {
        // BUSQUEDA SECUENCIAL: recorre el arreglo de a uno hasta encontrar el texto.
        // n = arreglo donde se busca, buscar = texto que queremos encontrar.
        // Devuelve la posicion donde lo encontro, o -1 si no esta.
        public int BuscarSecuencial(string[] n, string buscar)
        {
            for (int i = 0; i < n.Length; i++)           // i recorre desde 0 hasta el ultimo indice
                if (n[i] == buscar) return i;            // si el elemento actual es el buscado, devuelve su posicion
            return -1;                                   // termino el for sin encontrarlo
        }

        // BUSQUEDA BINARIA: solo funciona si el arreglo YA ESTA ORDENADO de menor a mayor.
        // Mira el elemento del medio y descarta la mitad donde seguro no esta.
        public int BuscarBinaria(int[] n, int buscar)
        {
            int ini = 0, fin = n.Length - 1;             // ini = primer indice, fin = ultimo indice
            while (ini <= fin)                           // mientras quede zona por revisar
            {
                int medio = (ini + fin) / 2;             // posicion central de la zona actual
                if (n[medio] == buscar) return medio;    // lo encontro: devuelve la posicion
                if (n[medio] < buscar) ini = medio + 1;  // el del medio es menor: buscar en la mitad derecha
                else fin = medio - 1;                    // el del medio es mayor: buscar en la mitad izquierda
            }
            return -1;                                   // la zona se vacio: no esta en el arreglo
        }

        // ORDENAMIENTO BURBUJA: compara vecinos de a pares y los intercambia si estan al reves.
        // En cada vuelta el numero mas grande "sube" hasta el final como una burbuja.
        // Modifica el mismo arreglo que recibe (void = no devuelve nada).
        public void Burbuja(int[] n)
        {
            for (int i = 0; i < n.Length - 1; i++)               // i = cantidad de vueltas completas
                for (int j = 0; j < n.Length - 1 - i; j++)       // j recorre pares; el "- i" evita revisar los ya ordenados del final
                    if (n[j] > n[j + 1])                         // si el actual es mayor que el siguiente...
                    { int a = n[j]; n[j] = n[j + 1]; n[j + 1] = a; }   // ...los intercambia usando "a" como variable temporal
        }

        // ORDENAMIENTO POR INSERCION: toma cada elemento y lo "inserta" en su lugar
        // dentro de la parte izquierda que ya esta ordenada (como ordenar cartas en la mano).
        public void Insercion(int[] n)
        {
            for (int i = 1; i < n.Length; i++)           // arranca en 1 porque el elemento 0 solo ya esta "ordenado"
            {
                int aux = n[i];                          // aux = el elemento que vamos a insertar
                int j = i - 1;                           // j = ultimo elemento de la parte ya ordenada
                while (j >= 0 && n[j] > aux)             // mientras haya elementos a la izquierda mayores que aux...
                { n[j + 1] = n[j]; j--; }                // ...los corre una posicion a la derecha
                n[j + 1] = aux;                          // pone aux en el hueco que quedo
            }
        }

        // ORDENAMIENTO POR SELECCION: busca el menor de la parte desordenada
        // y lo pone en la primera posicion de esa parte.
        public void Seleccion(int[] n)
        {
            for (int i = 0; i < n.Length - 1; i++)       // i = posicion que vamos a llenar con el menor
            {
                int menor = i;                           // supone que el menor esta en i
                for (int j = i + 1; j < n.Length; j++)   // revisa el resto del arreglo
                    if (n[j] < n[menor]) menor = j;      // si encuentra uno mas chico, guarda su posicion
                int aux = n[i]; n[i] = n[menor]; n[menor] = aux;   // intercambia el menor con la posicion i
            }
        }

        // RECURSIVIDAD: suma los primeros "n" valores del arreglo f (por ejemplo, felicidad por dia).
        // Una funcion recursiva se llama a si misma con un problema mas chico.
        public int SumarFelicidad(int[] f, int n)
        {
            if (n <= 0) return 0;                        // CASO BASE: si no quedan elementos, la suma es 0 y se corta la recursion
            return f[n - 1] + SumarFelicidad(f, n - 1);  // CASO RECURSIVO: ultimo elemento + la suma de los n-1 anteriores
        }
    }

    // ========================================================================
    // 4. GUARDADO (base de datos MySQL + archivo de texto)
    // ========================================================================
    // Todo lo que necesita guardar o leer datos esta en esta clase.
    // Patron que se repite en casi todos los metodos:
    //   1) crear una MySqlConnection con la cadena de conexion
    //   2) con.Open() para abrir la conexion
    //   3) armar el texto sql y un MySqlCommand
    //   4) pasarle los valores con parametros (@algo) para evitar inyeccion sql
    //   5) ejecutar el comando
    // "using" cierra y libera la conexion/comando automaticamente al terminar el bloque.
    public class Guardado
    {
        // cadena de conexion: servidor, nombre de la base de datos, usuario y contrasena
        string conexion = "server=localhost;database=MascotaVirtual;user=root;password=1234;";

        // GuardarTxt: agrega una linea con fecha y hora a un archivo de respaldo "backup.txt"
        public void GuardarTxt(string texto)
        {
            // StreamWriter escribe en un archivo; el "true" significa "append" (agregar al final sin borrar lo anterior)
            using (StreamWriter w = new StreamWriter("backup.txt", true))
                w.WriteLine(DateTime.Now + " - " + texto);   // escribe: fecha actual - texto, y salta de linea
        }

        // CrearJugador: inserta un jugador nuevo en la tabla players y devuelve el id que le asigno MySQL
        public int CrearJugador(string nombre)
        {
            using (MySqlConnection con = new MySqlConnection(conexion))   // crea la conexion con la cadena de arriba
            {
                con.Open();                                               // abre la conexion
                // dos sentencias juntas: el insert y luego last_insert_id() que devuelve el id recien generado
                string sql = "insert into players (nombre) values (@n); select last_insert_id();";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))     // comando = sql + conexion
                {
                    cmd.Parameters.AddWithValue("@n", nombre);            // reemplaza @n por el nombre recibido
                    return Convert.ToInt32(cmd.ExecuteScalar());          // ExecuteScalar devuelve el primer valor (el id) y lo pasa a int
                }
            }
        }

        // CrearMascota: inserta una mascota en la tabla pets ligada a un jugador y devuelve su id
        public int CrearMascota(int idJugador, string nombreMascota)
        {
            using (MySqlConnection con = new MySqlConnection(conexion))
            {
                con.Open();
                // inserta la mascota con las estadisticas iniciales (50,50,50,50 y salud 80) y devuelve el id generado
                string sql = "insert into pets (idplayer, nombre, hambre, diversion, higiene, energia, salud) values (@id, @n, 50, 50, 50, 50, 80); select last_insert_id();";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", idJugador);        // @id = dueno de la mascota
                    cmd.Parameters.AddWithValue("@n", nombreMascota);     // @n = nombre de la mascota
                    return Convert.ToInt32(cmd.ExecuteScalar());          // devuelve el id de la mascota nueva
                }
            }
        }

        // GuardarAccion: anota en la tabla actions_log que accion hizo la mascota y cuando
        public void GuardarAccion(int idMascota, string accion)
        {
            using (MySqlConnection con = new MySqlConnection(conexion))
            {
                con.Open();
                // now() es la funcion de MySQL que devuelve la fecha y hora actual
                string sql = "insert into actions_log (idpet, accion, fecha) values (@id, @a, now())";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", idMascota);        // a que mascota pertenece la accion
                    cmd.Parameters.AddWithValue("@a", accion);            // nombre de la accion ("alimentar", "jugar", etc.)
                    cmd.ExecuteNonQuery();                                // ExecuteNonQuery se usa cuando el sql NO devuelve datos (insert/update/delete)
                }
            }
        }

        // LeerMascotas: muestra en consola "jugador - mascota" de todos los registros
        public void LeerMascotas()
        {
            using (MySqlConnection con = new MySqlConnection(conexion))
            {
                con.Open();
                // INNER JOIN: une players con pets donde el idplayer coincide (solo jugadores que tienen mascota)
                string sql = "select players.nombre as jugador, pets.nombre as mascota from players inner join pets on pets.idplayer = players.idplayer";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    using (MySqlDataReader lector = cmd.ExecuteReader())  // ExecuteReader devuelve filas para ir leyendo una por una
                    {
                        while (lector.Read())                             // Read() avanza a la siguiente fila; devuelve false cuando no hay mas
                            Console.WriteLine(lector["jugador"] + " - " + lector["mascota"]);   // lee las columnas por su alias y las imprime
                    }
                }
            }
        }

        // ActualizarMascota: guarda en la base las estadisticas actuales de la mascota
        // m = la mascota con sus valores actuales, idMascota = que fila de pets actualizar
        public void ActualizarMascota(Mascota m, int idMascota)
        {
            using (MySqlConnection con = new MySqlConnection(conexion))
            {
                con.Open();
                string sql = "update pets set hambre=@h, diversion=@d, higiene=@hi, energia=@e, salud=@s where idpet=@id";
                using (MySqlCommand cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@h", m.hambre);          // nuevo valor de hambre
                    cmd.Parameters.AddWithValue("@d", m.diversion);       // nuevo valor de diversion
                    cmd.Parameters.AddWithValue("@hi", m.higiene);        // nuevo valor de higiene
                    cmd.Parameters.AddWithValue("@e", m.energia);         // nuevo valor de energia
                    cmd.Parameters.AddWithValue("@s", m.salud);           // nuevo valor de salud
                    cmd.Parameters.AddWithValue("@id", idMascota);        // el "where" asegura que solo se actualice ESA mascota
                    cmd.ExecuteNonQuery();                                // ejecuta el update
                }
            }
        }

        // BorrarSesion: elimina de la tabla sessions la sesion con ese id
        public void BorrarSesion(int id)
        {
            using (MySqlConnection con = new MySqlConnection(conexion))
            {
                con.Open();
                // aca el sql se pasa directo al constructor del comando, sin variable intermedia
                using (MySqlCommand cmd = new MySqlCommand("delete from sessions where idsession=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);               // id de la sesion a borrar
                    cmd.ExecuteNonQuery();                                // ejecuta el delete
                }
            }
        }

        // LlamarAlimentar: ejecuta el STORED PROCEDURE sp_alimentar de MySQL
        // y devuelve el mensaje que el procedimiento deja en su parametro de salida (@msg)
        public string LlamarAlimentar(int idMascota)
        {
            using (MySqlConnection con = new MySqlConnection(conexion))
            {
                con.Open();
                // call = llama a un procedimiento almacenado; @id entra y @msg sale
                using (MySqlCommand cmd = new MySqlCommand("call sp_alimentar(@id, @msg)", con))
                {
                    cmd.Parameters.AddWithValue("@id", idMascota);        // parametro de ENTRADA: la mascota a alimentar
                    // parametro de SALIDA: un varchar de hasta 100 caracteres que el procedimiento va a llenar
                    cmd.Parameters.Add("@msg", MySqlDbType.VarChar, 100).Direction = System.Data.ParameterDirection.Output;
                    cmd.ExecuteNonQuery();                                // ejecuta el procedimiento
                    return cmd.Parameters["@msg"].Value.ToString();       // lee el valor que dejo el procedimiento en @msg y lo devuelve como texto
                }
            }
        }
    }

    // ========================================================================
    // 5. VISUAL
    // ========================================================================
    // Dibuja cosas en pantalla usando solo rectangulos de colores y texto:
    // la mascota "de cuadrados", sus caras, accesorios, las barras y el color de fondo.
    // OJO: Game1 ya NO usa DibujarTodo en la version con imagenes (usa Movimiento.Dibujar),
    // pero la clase se conserva porque Game1 todavia usa DibujarBarra y ColorFondo.
    public class Visual
    {
        SpriteBatch spriteBatch;     // el "pincel" de MonoGame: con el se dibuja todo
        SpriteFont letra;            // la fuente para escribir texto en pantalla
        Texture2D cuadrado;          // una imagen de 1x1 pixel blanco que se estira y pinta para hacer rectangulos

        // Constructor: recibe el pincel, la fuente y el cuadrado desde Game1 y los guarda
        // sb = SpriteBatch, f = SpriteFont, c = Texture2D del cuadrado
        public Visual(SpriteBatch sb, SpriteFont f, Texture2D c)
        { spriteBatch = sb; letra = f; cuadrado = c; }

        // DibujarTodo: dibuja la mascota completa segun su estado y el accesorio activo.
        // m = la mascota, accesorio = que accion se esta mostrando (-1 ninguna, 0 comer, 1 jugar, 2 asear, 3 dormir)
        // salto = cuantos pixeles esta elevada (para la animacion de saltar al jugar)
        public void DibujarTodo(Mascota m, int accesorio, int salto)
        {
            string estado = m.Estado();          // pregunta una sola vez como esta la mascota y lo guarda
            int x = 450, y = 150 - salto;        // posicion base del dibujo; si salta, "y" baja (arriba en pantalla = y menor)

            // COLOR DEL CUERPO segun el estado (por defecto marron)
            Color cuerpo = Color.Brown;
            if (estado == "sucio") cuerpo = Color.Olive;                // sucio = verde oliva
            if (estado == "enfermo") cuerpo = Color.PaleVioletRed;      // enfermo = rosado palido
            if (estado == "muerto") cuerpo = Color.Gray;                // muerto = gris

            // Rectangle(x, y, ancho, alto): cada Draw pinta un rectangulo del color indicado
            spriteBatch.Draw(cuadrado, new Rectangle(x, y, 150, 100), cuerpo);               // cuerpo
            spriteBatch.Draw(cuadrado, new Rectangle(x + 25, y - 50, 100, 60), cuerpo);      // cabeza (arriba del cuerpo)
            spriteBatch.Draw(cuadrado, new Rectangle(x + 10, y - 50, 20, 40), Color.Black);  // oreja izquierda
            spriteBatch.Draw(cuadrado, new Rectangle(x + 120, y - 50, 20, 40), Color.Black); // oreja derecha
            spriteBatch.Draw(cuadrado, new Rectangle(x + 10, y + 100, 30, 20), Color.Black); // pata izquierda
            spriteBatch.Draw(cuadrado, new Rectangle(x + 110, y + 100, 30, 20), Color.Black);// pata derecha
            spriteBatch.Draw(cuadrado, new Rectangle(x + 150, y + 20, 30, 10), Color.Black); // cola
            spriteBatch.Draw(cuadrado, new Rectangle(x + 25, y + 10, 100, 10), Color.Red);   // collar rojo

            // CARA segun el estado
            if (estado == "muerto")
            {
                // ojos de X y boca X_X
                spriteBatch.DrawString(letra, "X       X", new Vector2(x + 45, y - 35), Color.Black);
                spriteBatch.DrawString(letra, "X_X", new Vector2(x + 65, y - 5), Color.Black);
            }
            else if (estado == "cansado" || accesorio == 3)   // cansado o durmiendo (accion 3 = dormir)
            {
                // ojos cerrados con guiones y "zZz" como boca
                spriteBatch.DrawString(letra, "-       -", new Vector2(x + 45, y - 35), Color.Black);
                spriteBatch.DrawString(letra, "zZz", new Vector2(x + 65, y - 5), Color.Black);
            }
            else
            {
                // ojos normales: dos cuadraditos negros
                spriteBatch.Draw(cuadrado, new Rectangle(x + 50, y - 30, 10, 10), Color.Black);
                spriteBatch.Draw(cuadrado, new Rectangle(x + 100, y - 30, 10, 10), Color.Black);
                string boca = ":)";                                      // boca por defecto: feliz
                if (estado == "triste") boca = ":(";                     // triste
                if (estado == "enfermo") boca = ":S";                    // enfermo
                if (estado == "hambriento") boca = ":O";                 // hambriento (boca abierta)
                spriteBatch.DrawString(letra, boca, new Vector2(x + 65, y - 5), Color.Black);   // dibuja la boca elegida
            }

            // DETALLES EXTRA segun el estado
            if (estado == "hambriento") spriteBatch.DrawString(letra, "tengo hambre!", new Vector2(x - 10, y - 80), Color.Red);   // cartel de hambre
            if (estado == "sucio") spriteBatch.DrawString(letra, "zzz", new Vector2(x + 160, y - 40), Color.Green);               // "moscas" verdes
            if (estado == "triste") spriteBatch.DrawString(letra, "lagrima", new Vector2(x + 140, y - 20), Color.Cyan);           // lagrima
            if (estado == "enfermo")
            {
                // una cruz roja sobre fondo blanco: un cuadrado blanco y una barra roja encima
                spriteBatch.Draw(cuadrado, new Rectangle(x + 45, y - 55, 20, 20), Color.White);
                spriteBatch.Draw(cuadrado, new Rectangle(x + 52, y - 55, 6, 20), Color.Red);
            }

            // ACCESORIOS: se muestran 2 segundos despues de hacer una accion
            if (accesorio == 0)   // comer
            {
                spriteBatch.Draw(cuadrado, new Rectangle(x - 20, y + 120, 120, 20), Color.White);     // plato blanco
                spriteBatch.Draw(cuadrado, new Rectangle(x, y + 105, 15, 15), Color.Brown);           // croqueta 1
                spriteBatch.Draw(cuadrado, new Rectangle(x + 30, y + 105, 15, 15), Color.Brown);      // croqueta 2
                spriteBatch.Draw(cuadrado, new Rectangle(x + 60, y + 105, 15, 15), Color.Brown);      // croqueta 3
                spriteBatch.DrawString(letra, "nom nom!", new Vector2(x + 10, y + 80), Color.Yellow); // texto
            }
            if (accesorio == 1)   // jugar
            {
                spriteBatch.Draw(cuadrado, new Rectangle(x + 170, y + 80, 35, 35), Color.Red);        // pelota roja
                spriteBatch.Draw(cuadrado, new Rectangle(x + 182, y + 80, 10, 35), Color.White);      // franja blanca de la pelota
                spriteBatch.DrawString(letra, "a jugar!", new Vector2(x + 140, y + 50), Color.Green); // texto
            }
            if (accesorio == 2)   // asear
            {
                spriteBatch.Draw(cuadrado, new Rectangle(x - 20, y - 20, 15, 15), Color.Cyan);        // burbuja 1
                spriteBatch.Draw(cuadrado, new Rectangle(x + 140, y - 30, 20, 20), Color.Cyan);       // burbuja 2
                spriteBatch.DrawString(letra, "limpio!", new Vector2(x + 40, y - 80), Color.Cyan);    // texto
            }
            if (accesorio == 3)   // dormir: tres "Z" que suben en escalera
            {
                spriteBatch.DrawString(letra, "Z", new Vector2(x + 140, y - 70), Color.White);
                spriteBatch.DrawString(letra, "Z", new Vector2(x + 160, y - 95), Color.White);
                spriteBatch.DrawString(letra, "Z", new Vector2(x + 180, y - 120), Color.White);
            }
        }

        // DibujarBarra: dibuja una barra de progreso para una estadistica.
        // x, y = donde va la barra; valor = estadistica (0 a 100); color = color de la parte llena
        public void DibujarBarra(int x, int y, int valor, Color color)
        {
            spriteBatch.Draw(cuadrado, new Rectangle(x, y, 200, 20), Color.Gray);        // fondo gris de 200 px de ancho (el "100%")
            spriteBatch.Draw(cuadrado, new Rectangle(x, y, valor * 2, 20), color);       // parte llena: valor*2 porque 100 -> 200 px
        }

        // ColorFondo: devuelve el color de fondo de la pantalla segun como se siente la mascota
        public Color ColorFondo(string estado, int accesorio)
        {
            if (estado == "enfermo") return Color.DarkRed;                       // enfermo = fondo rojo oscuro
            if (estado == "triste") return Color.Gray;                           // triste = fondo gris
            if (estado == "cansado" || accesorio == 3) return Color.DarkBlue;    // cansado o durmiendo = azul oscuro (de noche)
            return Color.CornflowerBlue;                                         // normal = el azul clasico de MonoGame
        }
    }

    // ========================================================================
    // 6. MOVIMIENTO
    // ========================================================================
    // Controla al perrito: su posicion, su velocidad, hacia donde mira, que imagen
    // se muestra y los limites de la pantalla. Se mueve con flechas o WASD y corre con Shift.
    // Varios metodos estan "repetidos" con distintos parametros (sobrecarga): el nombre
    // es igual pero C# elige cual usar segun los argumentos que le pases.
    public class Movimiento
    {
        // ---- las 4 imagenes del perrito (una por direccion) ----
        public Texture2D perritodefrente;              // imagen mirando hacia abajo / de frente
        public Texture2D perritoAtras;                 // imagen de espaldas (cuando va hacia arriba)
        public Texture2D perritodecostadoizquierdo;    // imagen de costado mirando a la izquierda
        public Texture2D perritodecostadopderecho;     // imagen de costado mirando a la derecha
        public Texture2D perritoActual;                // la imagen que se esta mostrando ahora mismo

        // ---- posicion y tamano en pantalla (en pixeles) ----
        public int x = 450;                            // posicion horizontal (0 = borde izquierdo)
        public int y = 150;                            // posicion vertical (0 = borde de arriba)
        public int ancho = 150;                        // ancho con el que se dibuja la imagen
        public int alto = 150;                         // alto con el que se dibuja la imagen

        // ---- velocidades (pixeles que se mueve por cada Update) ----
        public int velocidadNormal = 2;                // velocidad caminando
        public int velocidadSprint = 5;                // velocidad corriendo (con Shift)
        public int velocidad = 2;                      // velocidad que se esta usando en este momento
        public bool estaCorriendo = false;             // true si se esta apretando Shift
        public bool seEstaMoviendo = false;            // true si se movio en este Update
        public string direccion = "frente";            // hacia donde mira: "frente", "atras", "izquierda" o "derecha"

        // ---- limites: hasta donde puede llegar el perrito en la ventana ----
        public int limiteIzquierda = 0;                // x minima
        public int limiteDerecha = 550;                // x maxima (700 de ventana - 150 de ancho)
        public int limiteArriba = 0;                   // y minima
        public int limiteAbajo = 300;                  // y maxima (450 de ventana - 150 de alto)

        // CONSTRUCTOR 1 (sin parametros): deja todo en sus valores por defecto
        // Es el que usa Game1 con: new Movimiento()
        public Movimiento()
        {
            x = 450;                                   // posicion inicial en x
            y = 150;                                   // posicion inicial en y
            ancho = 150;                               // tamano inicial
            alto = 150;
            velocidadNormal = 2;                       // velocidades iniciales
            velocidadSprint = 5;
            velocidad = velocidadNormal;               // arranca caminando (no corriendo)
            estaCorriendo = false;
            seEstaMoviendo = false;
            direccion = "frente";                      // arranca mirando de frente
        }

        // CONSTRUCTOR 2: igual que el anterior pero permite elegir donde aparece el perrito
        // xInicial, yInicial = posicion de partida
        public Movimiento(int xInicial, int yInicial)
        {
            x = xInicial;                              // usa la posicion recibida en vez de 450,150
            y = yInicial;
            ancho = 150;
            alto = 150;
            velocidadNormal = 2;
            velocidadSprint = 5;
            velocidad = velocidadNormal;
            estaCorriendo = false;
            seEstaMoviendo = false;
            direccion = "frente";
        }

        // CARGAR version 1: carga las 4 imagenes directamente desde la carpeta Content.
        // ContentManager Content = el administrador de contenido de MonoGame (viene de Game1)
        public void Cargar(ContentManager Content)
        {
            perritodefrente = Content.Load<Texture2D>("perritodefrente");                       // carga la imagen "perritodefrente"
            perritoAtras = Content.Load<Texture2D>("perritoAtras");                             // carga la imagen de espaldas
            perritodecostadoizquierdo = Content.Load<Texture2D>("perritodecostadoizquierdo");   // carga la de costado izquierdo
            perritodecostadopderecho = Content.Load<Texture2D>("perritodecostadopderecho");     // carga la de costado derecho
            perritoActual = perritodefrente;                                                    // empieza mostrando la de frente
        }

        // CARGAR version 2 (la que usa Game1): recibe las 4 imagenes ya cargadas.
        // "this.algo" = la variable de la clase; "algo" solo = el parametro (tienen el mismo nombre)
        public void Cargar(Texture2D perritodefrente, Texture2D perritoAtras, Texture2D perritodecostadoizquierdo, Texture2D perritodecostadopderecho)
        {
            this.perritodefrente = perritodefrente;                           // guarda cada imagen recibida en el campo de la clase
            this.perritoAtras = perritoAtras;
            this.perritodecostadoizquierdo = perritodecostadoizquierdo;
            this.perritodecostadopderecho = perritodecostadopderecho;
            perritoActual = perritodefrente;                                  // empieza mirando de frente
        }

        // CARGAR version 3: igual que la 2 pero ademas fija la posicion inicial
        public void Cargar(Texture2D perritodefrente, Texture2D perritoAtras, Texture2D perritodecostadoizquierdo, Texture2D perritodecostadopderecho, int xInicial, int yInicial)
        {
            this.perritodefrente = perritodefrente;
            this.perritoAtras = perritoAtras;
            this.perritodecostadoizquierdo = perritodecostadoizquierdo;
            this.perritodecostadopderecho = perritodecostadopderecho;
            perritoActual = perritodefrente;
            x = xInicial;                                                     // posicion elegida
            y = yInicial;
        }

        // UPDATE version 1 (la que usa Game1): lee el teclado y mueve al perrito.
        // GameTime se recibe porque asi es la firma estandar de MonoGame (aca no se usa)
        public void Update(GameTime gameTime)
        {
            KeyboardState tecla = Keyboard.GetState();    // foto del estado actual del teclado (que teclas estan apretadas)

            // si Shift izquierdo O derecho esta apretado, esta corriendo
            estaCorriendo = tecla.IsKeyDown(Keys.LeftShift) || tecla.IsKeyDown(Keys.RightShift);

            if (estaCorriendo)
            {
                velocidad = velocidadSprint;              // corriendo: usa la velocidad rapida
            }
            else
            {
                velocidad = velocidadNormal;              // caminando: usa la velocidad normal
            }

            seEstaMoviendo = false;                       // se reinicia; si abajo se aprieta una tecla pasa a true

            // IZQUIERDA: flecha izquierda o tecla A
            if (tecla.IsKeyDown(Keys.Left) || tecla.IsKeyDown(Keys.A))
            {
                x -= velocidad;                           // restar a x = mover hacia la izquierda
                perritoActual = perritodecostadoizquierdo;// cambia la imagen a la de costado izquierdo
                direccion = "izquierda";                  // anota hacia donde mira
                seEstaMoviendo = true;                    // marca que se movio
            }

            // DERECHA: flecha derecha o tecla D
            if (tecla.IsKeyDown(Keys.Right) || tecla.IsKeyDown(Keys.D))
            {
                x += velocidad;                           // sumar a x = mover hacia la derecha
                perritoActual = perritodecostadopderecho;
                direccion = "derecha";
                seEstaMoviendo = true;
            }

            // ARRIBA: flecha arriba o tecla W
            if (tecla.IsKeyDown(Keys.Up) || tecla.IsKeyDown(Keys.W))
            {
                y -= velocidad;                           // en pantalla, y menor = mas arriba
                perritoActual = perritoAtras;             // se ve de espaldas
                direccion = "atras";
                seEstaMoviendo = true;
            }

            // ABAJO: flecha abajo o tecla S
            if (tecla.IsKeyDown(Keys.Down) || tecla.IsKeyDown(Keys.S))
            {
                y += velocidad;                           // y mayor = mas abajo
                perritoActual = perritodefrente;          // se ve de frente
                direccion = "frente";
                seEstaMoviendo = true;
            }

            // LIMITES: si se paso de un borde, lo vuelve a poner justo en el borde
            if (x < limiteIzquierda) x = limiteIzquierda;
            if (x > limiteDerecha) x = limiteDerecha;
            if (y < limiteArriba) y = limiteArriba;
            if (y > limiteAbajo) y = limiteAbajo;
        }

        // UPDATE version 2: hace exactamente lo mismo, pero recibe el teclado desde afuera
        // (util si otra clase ya leyo Keyboard.GetState() y no queres leerlo dos veces)
        public void Update(KeyboardState tecla)
        {
            estaCorriendo = tecla.IsKeyDown(Keys.LeftShift) || tecla.IsKeyDown(Keys.RightShift);   // Shift = correr

            if (estaCorriendo)
            {
                velocidad = velocidadSprint;
            }
            else
            {
                velocidad = velocidadNormal;
            }

            seEstaMoviendo = false;

            if (tecla.IsKeyDown(Keys.Left) || tecla.IsKeyDown(Keys.A))       // izquierda
            {
                x -= velocidad;
                perritoActual = perritodecostadoizquierdo;
                direccion = "izquierda";
                seEstaMoviendo = true;
            }
            if (tecla.IsKeyDown(Keys.Right) || tecla.IsKeyDown(Keys.D))      // derecha
            {
                x += velocidad;
                perritoActual = perritodecostadopderecho;
                direccion = "derecha";
                seEstaMoviendo = true;
            }
            if (tecla.IsKeyDown(Keys.Up) || tecla.IsKeyDown(Keys.W))         // arriba
            {
                y -= velocidad;
                perritoActual = perritoAtras;
                direccion = "atras";
                seEstaMoviendo = true;
            }
            if (tecla.IsKeyDown(Keys.Down) || tecla.IsKeyDown(Keys.S))       // abajo
            {
                y += velocidad;
                perritoActual = perritodefrente;
                direccion = "frente";
                seEstaMoviendo = true;
            }

            // mantiene al perrito dentro de los limites
            if (x < limiteIzquierda) x = limiteIzquierda;
            if (x > limiteDerecha) x = limiteDerecha;
            if (y < limiteArriba) y = limiteArriba;
            if (y > limiteAbajo) y = limiteAbajo;
        }

        // ---- METODOS DE MOVIMIENTO MANUAL: mueven un paso sin leer el teclado ----
        // (sirven si queres mover al perrito desde otro lugar del codigo, por ejemplo con botones)

        // mueve un paso a la izquierda y cambia la imagen
        public void MoverIzquierda()
        {
            x -= velocidad;
            perritoActual = perritodecostadoizquierdo;
            direccion = "izquierda";
            seEstaMoviendo = true;
        }

        // mueve un paso a la derecha y cambia la imagen
        public void MoverDerecha()
        {
            x += velocidad;
            perritoActual = perritodecostadopderecho;
            direccion = "derecha";
            seEstaMoviendo = true;
        }

        // mueve un paso hacia arriba (se ve de espaldas)
        public void MoverArriba()
        {
            y -= velocidad;
            perritoActual = perritoAtras;
            direccion = "atras";
            seEstaMoviendo = true;
        }

        // mueve un paso hacia abajo (se ve de frente)
        public void MoverAbajo()
        {
            y += velocidad;
            perritoActual = perritodefrente;
            direccion = "frente";
            seEstaMoviendo = true;
        }

        // ---- SPRINT MANUAL ----

        // activa el modo correr sin necesidad de apretar Shift
        public void ActivarSprint()
        {
            estaCorriendo = true;
            velocidad = velocidadSprint;
        }

        // vuelve al modo caminar
        public void DesactivarSprint()
        {
            estaCorriendo = false;
            velocidad = velocidadNormal;
        }

        // ---- METODOS PARA CAMBIAR CONFIGURACION ----

        // cambia las dos velocidades; si ya estaba corriendo o caminando, actualiza "velocidad" al instante
        public void CambiarVelocidad(int nuevaNormal, int nuevaSprint)
        {
            velocidadNormal = nuevaNormal;
            velocidadSprint = nuevaSprint;
            if (estaCorriendo)
            {
                velocidad = velocidadSprint;
            }
            else
            {
                velocidad = velocidadNormal;
            }
        }

        // teletransporta al perrito a una posicion
        public void CambiarPosicion(int nuevoX, int nuevoY)
        {
            x = nuevoX;
            y = nuevoY;
        }

        // cambia el tamano con el que se dibuja
        public void CambiarTamano(int nuevoAncho, int nuevoAlto)
        {
            ancho = nuevoAncho;
            alto = nuevoAlto;
        }

        // cambia los 4 limites de la zona por la que puede caminar
        public void CambiarLimites(int izquierda, int derecha, int arriba, int abajo)
        {
            limiteIzquierda = izquierda;
            limiteDerecha = derecha;
            limiteArriba = arriba;
            limiteAbajo = abajo;
        }

        // Reiniciar: lo deja como al principio (posicion, velocidad, direccion e imagen)
        public void Reiniciar()
        {
            x = 450;
            y = 150;
            velocidad = velocidadNormal;
            estaCorriendo = false;
            seEstaMoviendo = false;
            direccion = "frente";
            perritoActual = perritodefrente;
        }

        // ---- METODOS "GETTERS": solo devuelven informacion, no cambian nada ----

        // devuelve el rectangulo que ocupa el perrito (sirve para detectar colisiones)
        public Rectangle ObtenerRectangulo()
        {
            return new Rectangle(x, y, ancho, alto);
        }

        // devuelve la posicion como un Vector2 (par de decimales x,y)
        public Vector2 ObtenerPosicion()
        {
            return new Vector2(x, y);
        }

        // devuelve hacia donde mira: "frente", "atras", "izquierda" o "derecha"
        public string ObtenerDireccion()
        {
            return direccion;
        }

        // devuelve true si esta corriendo
        public bool EstaCorriendo()
        {
            return estaCorriendo;
        }

        // devuelve true si se movio en el ultimo Update
        public bool SeEstaMoviendo()
        {
            return seEstaMoviendo;
        }

        // ---- DIBUJAR ----

        // version 1 (la que usa Game1): dibuja la imagen actual en la posicion x,y con su tamano
        // Color.White = dibujar la imagen con sus colores originales, sin tenir
        public void Dibujar(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(perritoActual, new Rectangle(x, y, ancho, alto), Color.White);
        }

        // version 2: dibuja en una posicion distinta a la del perrito (dibujarX, dibujarY)
        public void Dibujar(SpriteBatch spriteBatch, int dibujarX, int dibujarY)
        {
            spriteBatch.Draw(perritoActual, new Rectangle(dibujarX, dibujarY, ancho, alto), Color.White);
        }

        // version 3: dibuja tenido con un color (ej: Color.Red lo pinta rojizo)
        public void Dibujar(SpriteBatch spriteBatch, Color color)
        {
            spriteBatch.Draw(perritoActual, new Rectangle(x, y, ancho, alto), color);
        }
    }

    // ========================================================================
    // 7. GAME1 (version con movimiento del perrito)
    // ========================================================================
    // Es la clase principal de MonoGame. Hereda de Game (": Game") y MonoGame
    // llama automaticamente a sus metodos en este orden:
    //   constructor -> Initialize -> LoadContent -> (Update -> Draw) repetido ~60 veces por segundo
    public class Game1 : Game
    {
        // ---- objetos de MonoGame ----
        GraphicsDeviceManager graphics;      // maneja la ventana y la tarjeta grafica (tamano, pantalla completa, etc.)
        SpriteBatch spriteBatch;             // el "pincel" que dibuja imagenes y texto
        SpriteFont letra;                    // la fuente de texto (archivo "letra" en Content)
        Texture2D cuadrado;                  // pixel blanco 1x1 que se estira para hacer rectangulos de colores
        Visual visual;                       // objeto que dibuja barras y calcula el color de fondo
        Movimiento movimiento = new Movimiento();   // objeto que mueve y dibuja al perrito

        // ---- objetos de la logica del juego ----
        Mascota mascota = new Mascota("firulais");  // la mascota con sus estadisticas iniciales
        Estructuras datos = new Estructuras();      // acciones, matriz de efectos y listas
        Guardado guardado = new Guardado();         // conexion con MySQL y archivo de texto
        Algoritmos algoritmos = new Algoritmos();   // algoritmos de busqueda y ordenamiento (declarado, todavia sin usar)

        // ---- variables de control ----
        float tiempo = 0;                    // segundos acumulados desde el ultimo "paso del tiempo" (cada 5 s la mascota se desgasta)
        float tiempoAccesorio = 0;           // segundos que le quedan al accesorio/animacion de la ultima accion
        int accesorio = -1;                  // accion activa: -1 = ninguna, 0 = comer, 1 = jugar, 2 = asear, 3 = dormir
        int salto = 0;                       // frames que le quedan al salto (se activa al jugar)
        int idJugador = 0;                   // id del jugador en la base de datos
        int idMascota = 0;                   // id de la mascota en la base de datos
        string mensaje = "cuida a firulais!";// texto que se muestra en el cuadro amarillo
        string pantalla = "juego";           // pantalla actual: "juego" o "fin"

        // ---- botones: Rectangle(x, y, ancho, alto) ----
        Rectangle botonAlimentar = new Rectangle(20, 350, 150, 40);    // boton de comer
        Rectangle botonJugar = new Rectangle(190, 350, 150, 40);       // boton de jugar
        Rectangle botonAsear = new Rectangle(360, 350, 150, 40);       // boton de asear
        Rectangle botonDormir = new Rectangle(530, 350, 150, 40);      // boton de dormir
        KeyboardState teclaAnterior;         // teclado del frame anterior (para detectar "recien apretada")
        MouseState mouseAnterior;            // mouse del frame anterior (para detectar "recien clickeado")

        // CONSTRUCTOR: se ejecuta una vez al crear el juego
        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);   // crea el administrador grafico ligado a este juego
            Content.RootDirectory = "Content";            // carpeta donde estan las imagenes y fuentes
            IsMouseVisible = true;                        // muestra el cursor del mouse sobre la ventana
        }

        // INITIALIZE: se ejecuta una vez, antes de cargar contenido. Se usa para configurar el juego.
        protected override void Initialize()
        {
            graphics.PreferredBackBufferWidth = 700;      // ancho de la ventana en pixeles
            graphics.PreferredBackBufferHeight = 450;     // alto de la ventana en pixeles
            graphics.ApplyChanges();                      // aplica el nuevo tamano

            idJugador = guardado.CrearJugador("jugador1");              // crea un jugador en MySQL y guarda su id
            idMascota = guardado.CrearMascota(idJugador, "firulais");   // crea la mascota de ese jugador y guarda su id
            base.Initialize();                            // llama al Initialize original de MonoGame (siempre al final)
        }

        // LOADCONTENT: se ejecuta una vez; aca se cargan imagenes y fuentes
        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);              // crea el pincel
            letra = Content.Load<SpriteFont>("letra");                  // carga la fuente "letra"
            cuadrado = new Texture2D(GraphicsDevice, 1, 1);             // crea una imagen vacia de 1x1 pixel
            cuadrado.SetData(new Color[] { Color.White });              // pinta ese unico pixel de blanco
            visual = new Visual(spriteBatch, letra, cuadrado);          // crea el objeto Visual pasandole lo que necesita

            // carga las 4 imagenes del perrito (los nombres son los de los archivos en Content, sin extension)
            movimiento.Cargar(
                Content.Load<Texture2D>("perritodefrente"),             // imagen de frente
                Content.Load<Texture2D>("perritoAtras"),                // imagen de espaldas
                Content.Load<Texture2D>("perritodecostadoizquierdo"),   // imagen costado izquierdo
                Content.Load<Texture2D>("perritodecostadopderecho")     // imagen costado derecho
            );
        }

        // HACERACCION: aplica una accion a la mascota. id: 0 = alimentar, 1 = jugar, 2 = asear, 3 = dormir
        void HacerAccion(int id)
        {
            // suma a cada estadistica el efecto de la fila "id" de la matriz (columnas 0..4)
            mascota.hambre += datos.efectos[id, 0];
            mascota.diversion += datos.efectos[id, 1];
            mascota.higiene += datos.efectos[id, 2];
            mascota.energia += datos.efectos[id, 3];
            mascota.salud += datos.efectos[id, 4];
            mascota.Limitar();                                // corrige para que nada se pase de 0..100

            // ATENCION: datos.historial y datos.eventos NO existen en la clase Estructuras de este proyecto.
            // Para que compile hay que agregarlos en Estructuras, por ejemplo:
            //   public List<string> historial = new List<string>();
            //   public List<string> eventos = new List<string>();
            datos.historial.Add(datos.acciones[id]);          // agrega el nombre de la accion a la lista "historial"
            datos.logs.AddLast(datos.acciones[id]);           // lo agrega a la lista enlazada de logs
            datos.eventos.Add(datos.acciones[id]);            // lo agrega a la lista "eventos"
            guardado.GuardarTxt(datos.acciones[id]);          // lo escribe en backup.txt con fecha y hora

            guardado.GuardarAccion(idMascota, datos.acciones[id]);   // lo guarda en la tabla actions_log de MySQL
            guardado.ActualizarMascota(mascota, idMascota);          // guarda las estadisticas nuevas en la tabla pets
            if (id == 0) mensaje = guardado.LlamarAlimentar(idMascota);   // si fue "alimentar", el mensaje lo da el stored procedure
            else mensaje = "hiciste: " + datos.acciones[id];              // si no, un mensaje simple

            accesorio = id;                                   // activa el accesorio de esa accion
            tiempoAccesorio = 2;                              // durara 2 segundos
            if (id == 1) salto = 15;                          // si fue "jugar", activa un salto de 15 frames
            if (mascota.salud <= 0)                           // si la salud llego a 0...
            {
                pantalla = "fin";                             // ...cambia a la pantalla de fin
                mensaje = "firulais murio...";
            }
        }

        // UPDATE: se ejecuta ~60 veces por segundo. Aca va la LOGICA (no se dibuja nada).
        // gameTime trae cuanto tiempo paso desde el frame anterior
        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape)) Exit();   // ESC cierra el juego

            // si estamos en la pantalla final, solo esperamos la tecla R
            if (pantalla == "fin")
            {
                if (Keyboard.GetState().IsKeyDown(Keys.R))
                {
                    mascota = new Mascota("firulais");        // crea una mascota nueva con stats iniciales
                    pantalla = "juego";                       // vuelve al juego
                    mensaje = "de nuevo!";
                }
                base.Update(gameTime);                        // llama al Update base de MonoGame
                return;                                       // sale: no ejecuta el resto del juego
            }

            movimiento.Update(gameTime);                      // mueve al perrito segun el teclado (flechas/WASD/Shift)

            // PASO DEL TIEMPO: cada 5 segundos la mascota se desgasta
            tiempo += (float)gameTime.ElapsedGameTime.TotalSeconds;   // suma los segundos transcurridos en este frame
            if (tiempo > 5)
            {
                tiempo = 0;                                   // reinicia el contador
                mascota.hambre += 5;                          // le da mas hambre
                mascota.diversion -= 5;                       // se aburre
                mascota.higiene -= 3;                         // se ensucia
                mascota.energia -= 4;                         // se cansa
                if (mascota.hambre >= 90 || mascota.higiene <= 10) mascota.salud -= 10;   // con mucha hambre o muy sucio pierde salud
                mascota.Limitar();                            // mantiene todo entre 0 y 100
                guardado.ActualizarMascota(mascota, idMascota);   // guarda los cambios en MySQL
                if (mascota.salud <= 0)                       // si murio...
                {
                    pantalla = "fin";
                    mensaje = "firulais murio...";
                }
            }

            // ACCESORIO: cuenta regresiva para quitar la animacion de la accion
            if (tiempoAccesorio > 0)
            {
                tiempoAccesorio -= (float)gameTime.ElapsedGameTime.TotalSeconds;   // resta el tiempo transcurrido
                if (tiempoAccesorio <= 0) accesorio = -1;     // al llegar a 0 quita el accesorio
            }
            if (salto > 0) salto--;                           // el salto baja 1 frame por vez hasta llegar a 0

            // TECLADO: teclas 1 a 4 para las acciones
            // "IsKeyDown ahora && IsKeyUp antes" = la tecla se acaba de apretar (evita repetir la accion mientras se mantiene)
            KeyboardState tecla = Keyboard.GetState();        // foto del teclado en este frame
            if (tecla.IsKeyDown(Keys.D1) && teclaAnterior.IsKeyUp(Keys.D1)) HacerAccion(0);   // tecla 1 = alimentar
            if (tecla.IsKeyDown(Keys.D2) && teclaAnterior.IsKeyUp(Keys.D2)) HacerAccion(1);   // tecla 2 = jugar
            if (tecla.IsKeyDown(Keys.D3) && teclaAnterior.IsKeyUp(Keys.D3)) HacerAccion(2);   // tecla 3 = asear
            if (tecla.IsKeyDown(Keys.D4) && teclaAnterior.IsKeyUp(Keys.D4)) HacerAccion(3);   // tecla 4 = dormir
            teclaAnterior = tecla;                            // guarda el teclado para compararlo en el proximo frame

            // MOUSE: click izquierdo sobre los botones
            MouseState mouse = Mouse.GetState();              // foto del mouse en este frame
            if (mouse.LeftButton == ButtonState.Pressed && mouseAnterior.LeftButton == ButtonState.Released)   // click recien hecho
            {
                Point p = new Point(mouse.X, mouse.Y);        // posicion del cursor como un punto
                if (botonAlimentar.Contains(p)) HacerAccion(0);   // Contains = el punto esta dentro del rectangulo
                if (botonJugar.Contains(p)) HacerAccion(1);
                if (botonAsear.Contains(p)) HacerAccion(2);
                if (botonDormir.Contains(p)) HacerAccion(3);
            }
            mouseAnterior = mouse;                            // guarda el mouse para el proximo frame
            base.Update(gameTime);                            // llama al Update base de MonoGame
        }

        // DRAW: se ejecuta ~60 veces por segundo despues de Update. Aca se DIBUJA todo.
        protected override void Draw(GameTime gameTime)
        {
            // pinta toda la pantalla con el color de fondo que corresponde al estado de la mascota
            GraphicsDevice.Clear(visual.ColorFondo(mascota.Estado(), accesorio));
            spriteBatch.Begin();                              // empieza a dibujar (todo Draw tiene que ir entre Begin y End)

            // PANTALLA DE FIN
            if (pantalla == "fin")
            {
                spriteBatch.DrawString(letra, "fin del juego", new Vector2(200, 150), Color.White);                  // titulo
                spriteBatch.DrawString(letra, mensaje, new Vector2(200, 200), Color.White);                          // mensaje
                spriteBatch.DrawString(letra, "apreta R para jugar de nuevo", new Vector2(200, 250), Color.Yellow);  // instruccion
                spriteBatch.End();                            // termina de dibujar
                base.Draw(gameTime);
                return;                                       // no dibuja la pantalla de juego
            }

            // TEXTOS DE ARRIBA
            spriteBatch.DrawString(letra, "mascota: " + mascota.nombre, new Vector2(20, 20), Color.White);   // nombre
            spriteBatch.DrawString(letra, "estado: " + mascota.Estado(), new Vector2(20, 50), Color.White);  // estado actual
            spriteBatch.Draw(cuadrado, new Rectangle(20, 75, 400, 30), Color.Yellow);                        // cuadro amarillo de fondo del mensaje
            spriteBatch.DrawString(letra, mensaje, new Vector2(30, 80), Color.Black);                        // el mensaje en negro

            // ESTADISTICAS: cada una tiene un texto con su valor y al lado una barra de color
            spriteBatch.DrawString(letra, "hambre: " + mascota.hambre, new Vector2(20, 120), Color.White);
            visual.DibujarBarra(150, 120, mascota.hambre, Color.Red);
            spriteBatch.DrawString(letra, "diversion: " + mascota.diversion, new Vector2(20, 150), Color.White);
            visual.DibujarBarra(150, 150, mascota.diversion, Color.Green);
            spriteBatch.DrawString(letra, "higiene: " + mascota.higiene, new Vector2(20, 180), Color.White);
            visual.DibujarBarra(150, 180, mascota.higiene, Color.Cyan);
            spriteBatch.DrawString(letra, "energia: " + mascota.energia, new Vector2(20, 210), Color.White);
            visual.DibujarBarra(150, 210, mascota.energia, Color.Orange);
            spriteBatch.DrawString(letra, "salud: " + mascota.salud, new Vector2(20, 240), Color.White);
            visual.DibujarBarra(150, 240, mascota.salud, Color.Pink);

            movimiento.Dibujar(spriteBatch);                  // dibuja la imagen del perrito en su posicion actual

            // BOTONES: rectangulos de colores con su texto encima
            spriteBatch.Draw(cuadrado, botonAlimentar, Color.Red);
            spriteBatch.Draw(cuadrado, botonJugar, Color.Green);
            spriteBatch.Draw(cuadrado, botonAsear, Color.Blue);
            spriteBatch.Draw(cuadrado, botonDormir, Color.Purple);
            spriteBatch.DrawString(letra, "1-Comer", new Vector2(30, 360), Color.White);
            spriteBatch.DrawString(letra, "2-Jugar", new Vector2(200, 360), Color.White);
            spriteBatch.DrawString(letra, "3-Asear", new Vector2(370, 360), Color.White);
            spriteBatch.DrawString(letra, "4-Dormir", new Vector2(540, 360), Color.White);
            spriteBatch.End();                                // termina de dibujar
            base.Draw(gameTime);                              // llama al Draw base de MonoGame
        }
    }
}
