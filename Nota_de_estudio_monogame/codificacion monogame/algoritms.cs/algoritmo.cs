// (archivo comentado: cada linea tiene una explicacion de lo que hace)
namespace MascotaVirtual
{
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
}
