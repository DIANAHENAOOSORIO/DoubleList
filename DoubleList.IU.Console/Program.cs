using System;
using DoubleList;

var list = new DoubleLinkedList<string>();
string option;

do
{
    option = Menu();

    switch (option)
    {
        case "1":
            Console.Write("Ingrese el dato (se insertará en orden ascendente): ");
            var data = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(data))
            {
                try
                {
                    list.InsertInOrder(data);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error al insertar: " + ex.Message);
                }
            }
            break;

        case "2":
            Console.WriteLine(list.GetForward());
            break;

        case "3":
            Console.WriteLine(list.GetBackward());
            break;

        case "4":
            list.SortDescending();
            Console.WriteLine("Lista invertida (descendente).");
            break;

        case "5":
            list.ShowModes();
            break;

        case "6":
            list.ShowGraph();
            break;

        case "7":
            Console.Write("Ingrese el elemento a buscar: ");
            var value = Console.ReadLine();
            if (value != null)
                Console.WriteLine(list.Exists(value) ? "Sí existe." : "No existe.");
            break;

        case "8":
            Console.Write("Ingrese el elemento a eliminar (una sola ocurrencia): ");
            var one = Console.ReadLine();
            if (one != null)
                list.RemoveOne(one);
            break;

        case "9":
            Console.Write("Ingrese el elemento a eliminar (todas las ocurrencias): ");
            var all = Console.ReadLine();
            if (all != null)
                list.RemoveAll(all);
            break;

        case "0":
            Console.WriteLine("Saliendo...");
            break;

        default:
            Console.WriteLine("Opción inválida. Intente de nuevo.");
            break;
    }

    Console.WriteLine();
} while (option != "0");

static string Menu()
{
    Console.WriteLine("===== MENÚ LISTA DOBLEMENTE LIGADA =====");
    Console.WriteLine("1. Adicionar (ingresa en orden ascendente)");
    Console.WriteLine("2. Mostrar hacia adelante");
    Console.WriteLine("3. Mostrar hacia atrás");
    Console.WriteLine("4. Ordenar descendentemente");
    Console.WriteLine("5. Mostrar la(s) moda(s)");
    Console.WriteLine("6. Mostrar gráfico");
    Console.WriteLine("7. Existe");
    Console.WriteLine("8. Eliminar una ocurrencia");
    Console.WriteLine("9. Eliminar todas las ocurrencias");
    Console.WriteLine("0. Salir");
    Console.Write("Seleccione una opción: ");
    return Console.ReadLine() ?? "0";
}
