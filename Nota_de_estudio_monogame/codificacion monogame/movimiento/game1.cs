// (archivo comentado: cada linea tiene una explicacion de lo que hace)
using Microsoft.Xna.Framework;                 // Game, Color, Rectangle, Vector2, Point, GameTime
using Microsoft.Xna.Framework.Graphics;        // SpriteBatch, Texture2D, SpriteFont
using Microsoft.Xna.Framework.Input;           // Keyboard, Mouse, Keys

namespace MascotaVirtual
{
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

            // historial, logs y eventos son listas de la clase Estructuras donde se anota cada accion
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
