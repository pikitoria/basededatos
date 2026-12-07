namespace MascotaVirtual
{
// Clase que contiene algoritmos de búsqueda,
// ordenamiento y recursividad
public class Algoritmos
{
// BUSQUEDA SECUENCIAL
// Recorre el arreglo elemento por elemento
// hasta encontrar el valor buscado
public int BuscarSecuencial(string[] n, string buscar)
{
// Recorre todas las posiciones del arreglo
for (int i = 0; i < n.Length; i++)
 
// Si encuentra el elemento devuelve la posición
if (n[i] == buscar)
return i;
 
// Si no lo encuentra devuelve -1
return -1;
}
 
 
// BUSQUEDA BINARIA
// Solo funciona con arreglos ordenados
// Va descartando la mitad de los elementos en cada paso
public int BuscarBinaria(int[] n, int buscar)
{
// Primer índice
int ini = 0;
 
// Último índice
int fin = n.Length - 1;
 
// Mientras exista un rango para buscar
while (ini <= fin)
{
// Calcula la posición del medio
int medio = (ini + fin) / 2;
 
// Si encontró el número
if (n[medio] == buscar)
return medio;
 
// Si el número buscado es mayor
// busca en la mitad derecha
if (n[medio] < buscar)
ini = medio + 1;
 
// Si es menor busca en la izquierda
else
fin = medio - 1;
}
 
// No encontrado
return -1;
}
 
 
// ORDENAMIENTO BURBUJA
// Compara elementos vecinos e intercambia posiciones
// si están en el orden incorrecto
public void Burbuja(int[] n)
{
// Cantidad de pasadas
for (int i = 0; i < n.Length - 1; i++)
 
// Compara elementos vecinos
for (int j = 0; j < n.Length - 1 - i; j++)
 
// Si el elemento actual es mayor
if (n[j] > n[j + 1])
{
// Intercambio usando variable auxiliar
int a = n[j];
n[j] = n[j + 1];
n[j + 1] = a;
}
}
 
 
// ORDENAMIENTO POR INSERCIÓN
// Toma cada elemento y lo coloca
// en la posición correcta
public void Insercion(int[] n)
{
// Empieza desde el segundo elemento
for (int i = 1; i < n.Length; i++)
{
// Guarda temporalmente el valor actual
int aux = n[i];
 
// Posición anterior
int j = i - 1;
 
// Mientras haya números mayores a aux
while (j >= 0 && n[j] > aux)
{
// Desplaza los elementos una posición
n[j + 1] = n[j];
j--;
}
 
// Inserta el valor en su lugar correcto
n[j + 1] = aux;
}
}
 
 
// ORDENAMIENTO POR SELECCIÓN
// Busca el menor elemento y lo coloca adelante
public void Seleccion(int[] n)
{
// Recorre cada posición del arreglo
for (int i = 0; i < n.Length - 1; i++)
{
// Supone que el menor está en i
int menor = i;
 
// Busca si existe uno más pequeño
for (int j = i + 1; j < n.Length; j++)
 
if (n[j] < n[menor])
menor = j;
 
// Intercambia el menor encontrado
// con la posición actual
int aux = n[i];
n[i] = n[menor];
n[menor] = aux;
}
}
 
 
// RECURSIVIDAD
// Suma todos los valores del arreglo
// llamándose a sí misma
public int SumarFelicidad(int[] f, int n)
{
// Caso base:
// cuando ya no quedan elementos para sumar
if (n <= 0)
return 0;
 
// Toma el último elemento y suma
// el resultado de la llamada recursiva
return f[n - 1] + SumarFelicidad(f, n - 1);
}
}
}
Resumen para acordarte en el examen
C#
// BuscarSecuencial -> busca uno por uno.
 
// BuscarBinaria -> busca dividiendo el arreglo por la mitad.
// Requiere arreglo ordenado.
 
// Burbuja -> compara vecinos e intercambia.
 
// Insercion -> inserta cada elemento donde corresponde.
 
// Seleccion -> busca el menor y lo coloca adelante.
 
// SumarFelicidad -> ejemplo de función recursiva.
