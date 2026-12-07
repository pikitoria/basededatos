// (archivo comentado: cada linea tiene una explicacion de lo que hace)
using Microsoft.Xna.Framework;                 // Color, Rectangle, Vector2
using Microsoft.Xna.Framework.Graphics;        // SpriteBatch, Texture2D, SpriteFont

namespace MascotaVirtual
{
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
}
