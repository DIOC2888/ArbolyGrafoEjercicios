using System;

class Nodo
{
    public int Valor;
    public Nodo Izquierdo;
    public Nodo Derecho;

    public Nodo(int valor)
    {
        Valor = valor;
        Izquierdo = null;
        Derecho = null;
    }
}

class ArbolBinarioBusqueda
{
    private Nodo raiz;

    public ArbolBinarioBusqueda()
    {
        raiz = null;
    }

    // Insertar en ABB
    public void Insertar(int valor)
    {
        raiz = InsertarRec(raiz, valor);
    }

    private Nodo InsertarRec(Nodo nodo, int valor)
    {
        if (nodo == null)
        {
            nodo = new Nodo(valor);
            return nodo;
        }

        if (valor < nodo.Valor)
        {
            nodo.Izquierdo = InsertarRec(nodo.Izquierdo, valor);
        }
        else
        {
            nodo.Derecho = InsertarRec(nodo.Derecho, valor);
        }

        return nodo;
    }

    // Sumar todos los valores del árbol
    public int SumarValores()
    {
        return SumarValoresRec(raiz);
    }

    private int SumarValoresRec(Nodo nodo)
    {
        if (nodo == null)
            return 0;

        return nodo.Valor + SumarValoresRec(nodo.Izquierdo) + SumarValoresRec(nodo.Derecho);
    }

    // Contar pares e impares
    public void ContarParesImpares(out int pares, out int impares)
    {
        pares = 0;
        impares = 0;
        ContarParesImparesRec(raiz, ref pares, ref impares);
    }

    private void ContarParesImparesRec(Nodo nodo, ref int pares, ref int impares)
    {
        if (nodo == null)
            return;

        if (nodo.Valor % 2 == 0)
            pares++;
        else
            impares++;

        ContarParesImparesRec(nodo.Izquierdo, ref pares, ref impares);
        ContarParesImparesRec(nodo.Derecho, ref pares, ref impares);
    }

    // Recorrido postorden
    public void ImprimirPostorden()
    {
        ImprimirPostordenRec(raiz);
    }

    private void ImprimirPostordenRec(Nodo nodo)
    {
        if (nodo == null)
            return;

        ImprimirPostordenRec(nodo.Izquierdo);
        ImprimirPostordenRec(nodo.Derecho);
        Console.Write(nodo.Valor + " ");
    }
}

class Program
{
    static void Main()
    {
        ArbolBinarioBusqueda arbol = new ArbolBinarioBusqueda();

        Console.Write("¿Cuántos valores desea ingresar en el árbol? ");
        int n = int.Parse(Console.ReadLine() ?? "0");

        for (int i = 1; i <= n; i++)
        {
            Console.Write($"Ingrese el valor #{i}: ");
            int valor = int.Parse(Console.ReadLine() ?? "0");
            arbol.Insertar(valor);
        }

        int suma = arbol.SumarValores();
        arbol.ContarParesImpares(out int pares, out int impares);

        Console.WriteLine("\nResultados:");
        Console.WriteLine($"Suma de todos los valores del árbol: {suma}");
        Console.WriteLine($"Cantidad de nodos con números pares: {pares}");
        Console.WriteLine($"Cantidad de nodos con números impares: {impares}");

        Console.WriteLine("\nRecorrido postorden del árbol:");
        arbol.ImprimirPostorden();
        Console.WriteLine();

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();
    }
}
