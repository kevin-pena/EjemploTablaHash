using System;
using System.Collections.Generic;

namespace EjemploTablaHash
{
    class TablaHash
    {
        private const int TAMANO = 10;
        private LinkedList<(string clave, string valor)>[] tabla;

        public TablaHash()
        {
            tabla = new LinkedList<(string clave, string valor)>[TAMANO];
        }

        private int FuncionHash(string clave)
        {
            int hash = 0;
            foreach (char c in clave)
                hash += c;
            return hash % TAMANO;
        }

        public void Insertar(string clave, string valor)
        {
            int indice = FuncionHash(clave);
            Console.WriteLine($" Clave '{clave}' generó índice {indice}");

            if (tabla[indice] == null)
                tabla[indice] = new LinkedList<(string, string)>();

            // Verifica si la clave ya existe y la reemplaza
            foreach (var par in tabla[indice])
            {
                if (par.clave == clave)
                {
                    tabla[indice].Remove(par);
                    break;
                }
            }

            tabla[indice].AddLast((clave, valor));
        }

        public string Buscar(string clave)
        {
            int indice = FuncionHash(clave);
            if (tabla[indice] != null)
            {
                foreach (var par in tabla[indice])
                {
                    if (par.clave == clave)
                        return par.valor;
                }
            }
            return null;
        }

        public void MostrarTabla()
        {
            Console.WriteLine("\n=== Contenido de la Tabla Hash ===");
            for (int i = 0; i < TAMANO; i++)
            {
                Console.Write($"[{i}] -> ");
                if (tabla[i] != null)
                {
                    foreach (var par in tabla[i])
                        Console.Write($"({par.clave}, {par.valor}) ");
                }
                Console.WriteLine();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            TablaHash tabla = new TablaHash();
            Dictionary<string, string> diccionario = new Dictionary<string, string>();
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("=== DEMO: TABLA HASH y DICTIONARY ===\n");
                Console.WriteLine("1. Insertar elemento");
                Console.WriteLine("2. Buscar elemento");
                Console.WriteLine("3. Mostrar tabla hash");
                Console.WriteLine("4. Mostrar Dictionary");
                Console.WriteLine("5. Salir");
                Console.Write("\n→ Opción: ");

                string opcion = Console.ReadLine();
                Console.Clear();

                switch (opcion)
                {
                    case "1":
                        Console.WriteLine("=== Insertar Elemento ===");
                        Console.Write("Ingrese la clave: ");
                        string clave = Console.ReadLine();

                        Console.Write("Ingrese el valor: ");
                        string valor = Console.ReadLine();

                        tabla.Insertar(clave, valor);
                        diccionario[clave] = valor;

                        Console.WriteLine("\n Elemento insertado.");
                        Pausar();
                        break;

                    case "2":
                        Console.WriteLine("=== Buscar Elemento ===");
                        Console.Write("Ingrese la clave a buscar: ");
                        string claveBuscar = Console.ReadLine();

                        string valorTabla = tabla.Buscar(claveBuscar);
                        string valorDiccionario = diccionario.ContainsKey(claveBuscar)
                            ? diccionario[claveBuscar]
                            : null;

                        Console.WriteLine("\n--- Resultado ---");
                        Console.WriteLine($"Tabla Hash → {(valorTabla ?? "No encontrado")}");
                        Console.WriteLine($"Dictionary → {(valorDiccionario ?? "No encontrado")}");
                        Pausar();
                        break;

                    case "3":
                        tabla.MostrarTabla();
                        Pausar();
                        break;

                    case "4":
                        Console.WriteLine("=== Contenido del Dictionary ===");
                        foreach (var par in diccionario)
                            Console.WriteLine($"{par.Key} → {par.Value}");
                        Pausar();
                        break;

                    case "5":
                        continuar = false;
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        Pausar();
                        break;
                }
            }

            Console.Clear();
            Console.WriteLine("Prueba tabla hash y dictinary");
        }

        // Método auxiliar para pausar y limpiar la consola
        static void Pausar()
        {
            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}