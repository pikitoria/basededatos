// (archivo comentado: cada linea tiene una explicacion de lo que hace)
using System;                                  // Console, DateTime, Convert
using System.IO;                               // StreamWriter
using MySqlConnector;                          // conexion con MySQL

namespace MascotaVirtual
{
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
}
