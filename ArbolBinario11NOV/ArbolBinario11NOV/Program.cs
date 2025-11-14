using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArbolBinario11NOV
{
    // Rec = Recursivo
    // Clase que representa un nodo del árbol binario.
    // Cada nodo almacena un valor entero y referencias a sus hijos izquierdo y derecho.
    class Nodo
    {
        public int Valor;   // Valor almacenado en el nodo
        public Nodo Izq;    // Referencia al hijo izquierdo (null si no existe)
        public Nodo Der;    // Referencia al hijo derecho (null si no existe)

        // Constructor: inicializa el nodo con un valor y sin hijos.
        public Nodo(int valor)
        {
            Valor = valor;
            Izq = null;
            Der = null;
        }
    }

    // Implementación básica de un árbol binario de búsqueda (BST).
    class ArbolBinario
    {
        public Nodo Raiz; // Raíz del árbol (null si el árbol está vacío)

        // Método público para insertar un valor en el árbol.
        // Actualiza la raíz con el resultado de la inserción recursiva.
        public void Insertar(int valor) => Raiz = InsertarRec(Raiz, valor);

        // Inserción recursiva en el BST.
        // - Si el nodo actual es null, crea un nuevo nodo con el valor.
        // - Si el valor es menor que el nodo actual, se inserta en el subárbol izquierdo.
        // - Si es mayor, se inserta en el subárbol derecho.
        // - Si es igual, se ignora para evitar duplicados (comportamiento actual).
        private Nodo InsertarRec(Nodo actual, int valor)
        {
            if (actual == null)
            {
                return new Nodo(valor); // Caso base: insertar aquí
            }
            if (valor < actual.Valor)
            {
                // Insertar en el subárbol izquierdo y actualizar la referencia
                actual.Izq = InsertarRec(actual.Izq, valor);
            }
            else if (valor > actual.Valor)
            {
                // Insertar en el subárbol derecho y actualizar la referencia
                actual.Der = InsertarRec(actual.Der, valor);
            }
            // Si el valor es igual, no se hace nada (no se permiten duplicados)
            return actual;
        }

        // Método para iniciar el recorrido en preorden desde la raíz.
        public void Preorden() => PreordenRec(Raiz);

        // Recorrido preorden (raíz, izquierda, derecha) recursivo.
        // Imprime el valor de cada nodo en el orden visitado.
        private void PreordenRec(Nodo actual)
        {
            if (actual == null)
            {
                return; // Caso base: no hay nodo que visitar
            }
            Console.WriteLine(actual.Valor + " "); // Procesar la raíz del subárbol
            PreordenRec(actual.Izq); // Recorrer subárbol izquierdo
            PreordenRec(actual.Der); // Recorrer subárbol derecho
        }

        // Devuelve la cantidad total de nodos del árbol.
        public int ContarNodos() => ContarRec(Raiz);

        // Cuenta nodos recursivamente:
        // - Si el nodo es null devuelve 0.
        // - Si no, cuenta 1 por el nodo actual más los nodos de los hijos.
        private int ContarRec(Nodo actual)
        {
            if (actual == null) return 0;
            return 1 + ContarRec(actual.Izq) + ContarRec(actual.Der);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Arbol Binario de Busqueda");
            Console.WriteLine("Ingrese valores enteros separados por espacios: ");

            // Leer una línea completa desde la consola
            string linea = Console.ReadLine();

            // Si el usuario no introduce nada (o sólo espacios), finalizar el programa.
            if (string.IsNullOrWhiteSpace(linea))
            {
                Console.WriteLine("No se ingresaron datos. Programa finalizado.");
                return;
            }

            // Separar la línea en tokens utilizando espacios, tabulaciones, comas y punto y coma.
            // Se eliminan entradas vacías resultantes de separadores consecutivos.
            var tokens = linea.Split(new[] { ' ', '\t', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

            var arbol = new ArbolBinario(); // Crear instancia del árbol
            int insertados = 0; // Contador de valores válidos insertados

            // Intentar convertir cada token a entero e insertarlo en el árbol.
            // Si el token no es un entero válido, se informa y se omite.
            foreach (var t in tokens)
            {
                if (int.TryParse(t, out int v))
                {
                    arbol.Insertar(v);
                    insertados++;
                }
                else
                {
                    Console.WriteLine($"Aviso: '{t}' no es un entero válido y se omitió.");
                }
            }

            // Si no se insertó ningún valor válido, finalizar.
            if (insertados == 0)
            {
                Console.WriteLine("No se insertó ningún valor válido. Programa finalizado.");
                return;
            }

            // Mostrar recorrido en preorden y la cantidad total de nodos.
            Console.Write("\nRecorrido preorden: \n");
            arbol.Preorden();
            Console.WriteLine();

            int total = arbol.ContarNodos();
            Console.WriteLine($"\nCantidad de nodos del árbol: {total}");
        }
    }
}