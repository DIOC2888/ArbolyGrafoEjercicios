using System;

class Nodo
{
    public int Valor;
    public Nodo Izq;
    public Nodo Der;

    public Nodo(int v)
    {
        Valor = v;
        Izq = null;
        Der = null;
    }
}

class ArbolBinario
{
    public Nodo Raiz;

    public ArbolBinario()
    {
        Raiz = null;
    }


    public void Insertar(int valor)
    {
        Raiz = InsertarRec(Raiz, valor);
    }

    private Nodo InsertarRec(Nodo actual, int valor)
    {
        if (actual == null) return new Nodo(valor);

        if (valor < actual.Valor)
            actual.Izq = InsertarRec(actual.Izq, valor);
        else
            actual.Der = InsertarRec(actual.Der, valor);

        return actual;
    }

    // Crear árbol espejo
    public Nodo CrearEspejo(Nodo nodo)
    {
        if (nodo == null)
            return null;

        Nodo nuevo = new Nodo(nodo.Valor);
        nuevo.Izq = CrearEspejo(nodo.Der);  // intercambio
        nuevo.Der = CrearEspejo(nodo.Izq);

        return nuevo;
    }

    // RECORRIDOS
    public void Inorden(Nodo n)
    {
        if (n == null) return;
        Inorden(n.Izq);
        Console.Write(n.Valor + " ");
        Inorden(n.Der);
    }

    public void Preorden(Nodo n)
    {
        if (n == null) return;
        Console.Write(n.Valor + " ");
        Preorden(n.Izq);
        Preorden(n.Der);
    }

    public void Postorden(Nodo n)
    {
        if (n == null) return;
        Postorden(n.Izq);
        Postorden(n.Der);
        Console.Write(n.Valor + " ");
    }
}

class Program
{
    static void Main()
    {
        ArbolBinario arbol = new ArbolBinario();

        Console.Write("¿Cuántos valores desea ingresar en el árbol? ");
        int n = int.Parse(Console.ReadLine() ?? "0");

        for (int i = 1; i <= n; i++)
        {
            Console.Write($"Ingrese el valor #{i}: ");
            int valor = int.Parse(Console.ReadLine() ?? "0");
            arbol.Insertar(valor);
        }

        // Crear espejo
        Nodo espejo = arbol.CrearEspejo(arbol.Raiz);

        Console.WriteLine("\nÁrbol ESPEJO en INORDEN:");
        arbol.Inorden(espejo);

        Console.WriteLine("\n\nÁrbol ESPEJO en PREORDEN:");
        arbol.Preorden(espejo);

        Console.WriteLine("\n\nÁrbol ESPEJO en POSTORDEN:");
        arbol.Postorden(espejo);

        Console.WriteLine("\n\nPresione una tecla para salir...");
        Console.ReadKey();
    }
}
