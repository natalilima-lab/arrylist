using System;
using System.Collections;

class Program
{
    static ArrayList listaDatos = new ArrayList();

    static void Main(string[] args)
    {
        bool activo = true;
        while (activo)
        {
            Console.Clear();
            Console.WriteLine("BIENVENIDOS A SUPER SELECTOS");
            Console.WriteLine("1. Admin,2. Usuario,3. Salir");
            string op = Console.ReadLine();

            if (op == "1") MenuAdmin();
            else if (op == "2") MenuUsuario();
            else if (op == "3") activo = false;
        }
    }

    static void MenuAdmin()
    {
        Console.Write("Usuario: ");
        Console.ReadLine();
        Console.Write("Password: ");
        Console.ReadLine();

        bool menu = true;
        while (menu)
        {
            Console.Clear();
            Console.WriteLine("1. Crear,2. Leer,3. Actualizar,4. Borrar,5. Volver");
            string op = Console.ReadLine();

            if (op == "1")
            {
                Console.Write("Dato: ");
                listaDatos.Add(Console.ReadLine());
            }
            else if (op == "2")
            {
                Mostrar();
                Console.ReadLine();
            }
            else if (op == "3")
            {
                Mostrar();
                Console.Write("ID: ");
                int id = int.Parse(Console.ReadLine());
                if (id >= 0 && id < listaDatos.Count)
                {
                    Console.Write("Nuevo: ");
                    listaDatos[id] = Console.ReadLine();
                }
            }
            else if (op == "4")
            {
                Mostrar();
                Console.Write("ID: ");
                int id = int.Parse(Console.ReadLine());
                if (id >= 0 && id < listaDatos.Count) listaDatos.RemoveAt(id);
            }
            else if (op == "5") menu = false;
        }
    }

    static void MenuUsuario()
    {
        Console.Write("Usuario: ");
        Console.ReadLine();
        Console.Write("Password: ");
        Console.ReadLine();

        Console.Clear();
        Mostrar();
        Console.ReadLine();
    }

    static void Mostrar()
    {
        for (int i = 0; i < listaDatos.Count; i++)
        {
            Console.WriteLine(i + ": " + listaDatos[i]);
        }
    }
}

















