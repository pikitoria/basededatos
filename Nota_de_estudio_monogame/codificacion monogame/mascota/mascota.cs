// (archivo comentado: cada linea tiene una explicacion de lo que hace)
using System;                                  // Math.Clamp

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
}
