// (archivo comentado: cada linea tiene una explicacion de lo que hace)
using Microsoft.Xna.Framework;                 // Color, Rectangle, Vector2, GameTime
using Microsoft.Xna.Framework.Content;         // ContentManager
using Microsoft.Xna.Framework.Graphics;        // SpriteBatch, Texture2D
using Microsoft.Xna.Framework.Input;           // Keyboard, Keys

namespace MascotaVirtual
{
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
}
