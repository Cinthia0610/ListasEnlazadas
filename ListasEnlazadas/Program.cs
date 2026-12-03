using System;
using System.Diagnostics;

MiListaEnlazada lista = new MiListaEnlazada();
int opcion;

do
{
    Console.WriteLine();
    Console.WriteLine(" LISTA ENLAZADA ");
    Console.WriteLine("Elementos en la lista: " + lista.Cantidad);
    Console.WriteLine(" 1. Agregar");
    Console.WriteLine(" 2. Insertar");
    Console.WriteLine(" 3. Eliminar");
    Console.WriteLine(" 4. Cambiar");
    Console.WriteLine(" 5. Mostrar Lista");
    Console.WriteLine(" 6. Llenar Aleatoriamente");
    Console.WriteLine(" 7. Obtener Pares");
    Console.WriteLine(" 8. Obtener Primos");
    Console.WriteLine(" 9. Búsqueda Secuencial");
    Console.WriteLine("10. Búsqueda Mejorada");
    Console.WriteLine("11. Buscar Todos");
    Console.WriteLine("12. Ordenamiento Burbuja");
    Console.WriteLine("13. Ordenamiento Selección");
    Console.WriteLine("14. Ordenamiento Inserción");
    Console.WriteLine("15. Salir");
    opcion = LeerEntero("Elige una opción: ");
    Console.WriteLine();

    switch (opcion)
    {
        case 1:
            {
                int valor = LeerEntero("Valor a agregar: ");
                lista.Agregar(valor);
                Console.WriteLine("Valor agregado al final.");
                break;
            }
        case 2:
            {
                int posicion = LeerEntero("Posición (0 a " + lista.Cantidad + "): ");
                int valor = LeerEntero("Valor: ");
                if (lista.Insertar(posicion, valor))
                    Console.WriteLine("Valor insertado.");
                else
                    Console.WriteLine("Posición no válida.");
                break;
            }
        case 3:
            {
                if (lista.EstaVacia) { Console.WriteLine("La lista está vacía."); break; }
                Console.WriteLine("1) Eliminar por posición   2) Eliminar por valor");
                int tipo = LeerEntero("Opción: ");
                if (tipo == 1)
                {
                    int posicion = LeerEntero("Posición: ");
                    Console.WriteLine(lista.EliminarPorPosicion(posicion) ? "Elemento eliminado." : "Posición no válida.");
                }
                else if (tipo == 2)
                {
                    int valor = LeerEntero("Valor: ");
                    Console.WriteLine(lista.EliminarPorValor(valor) ? "Elemento eliminado." : "Valor no encontrado.");
                }
                else
                    Console.WriteLine("Opción no válida.");
                break;
            }
        case 4:
            {
                int posicion = LeerEntero("Posición: ");
                int valor = LeerEntero("Nuevo valor: ");
                Console.WriteLine(lista.Cambiar(posicion, valor) ? "Valor cambiado." : "Posición no válida.");
                break;
            }
        case 5:
            MostrarLista(lista);
            break;
        case 6:
            {
                int cantidad = LeerEntero("¿Cuántos elementos? ");
                int minimo = LeerEntero("Valor mínimo: ");
                int maximo = LeerEntero("Valor máximo: ");
                int semilla = LeerEntero("Semilla (usa la misma para repetir los mismos datos, ej. 123): ");
                Stopwatch cronometro = Stopwatch.StartNew();
                lista.Llenar(cantidad, minimo, maximo, semilla);
                cronometro.Stop();
                Console.WriteLine("Lista llenada con " + lista.Cantidad + " elementos.");
                MiListaEnlazada.MostrarTiempo(cronometro);
                break;
            }
        case 7:
            {
                Stopwatch cronometro = Stopwatch.StartNew();
                MiListaEnlazada pares = lista.ObtenerPares();
                cronometro.Stop();
                Console.WriteLine("Pares encontrados: " + pares.Cantidad);
                Console.WriteLine(pares.ToString(100));
                MiListaEnlazada.MostrarTiempo(cronometro);
                break;
            }
        case 8:
            {
                Stopwatch cronometro = Stopwatch.StartNew();
                MiListaEnlazada primos = lista.ObtenerPrimos();
                cronometro.Stop();
                Console.WriteLine("Primos encontrados: " + primos.Cantidad);
                Console.WriteLine(primos.ToString(100));
                MiListaEnlazada.MostrarTiempo(cronometro);
                break;
            }
        case 9:
            {
                int valor = LeerEntero("Valor a buscar: ");
                Stopwatch cronometro = Stopwatch.StartNew();
                int posicion = lista.BusquedaSecuencial(valor);
                cronometro.Stop();
                if (posicion >= 0)
                    Console.WriteLine("Valor encontrado en la posición " + posicion);
                else
                    Console.WriteLine("El valor no se encontró en la lista.");
                MiListaEnlazada.MostrarTiempo(cronometro);
                break;
            }
        case 10:
            {
                int valor = LeerEntero("Valor a buscar: ");
                Stopwatch cronometro = Stopwatch.StartNew();
                int posicion = lista.BusquedaSecuencialMejorada(valor, out long comparaciones);
                cronometro.Stop();
                if (posicion >= 0)
                    Console.WriteLine("Valor encontrado en la posición " + posicion);
                else
                    Console.WriteLine("El valor no se encontró en la lista.");
                Console.WriteLine("Comparaciones realizadas: " + comparaciones);
                MiListaEnlazada.MostrarTiempo(cronometro);
                break;
            }
        case 11:
            {
                int valor = LeerEntero("Valor a buscar: ");
                Stopwatch cronometro = Stopwatch.StartNew();
                MiListaEnlazada posiciones = lista.BuscarTodos(valor);
                cronometro.Stop();
                if (posiciones.EstaVacia)
                    Console.WriteLine("El valor no se encontró en la lista.");
                else
                {
                    Console.WriteLine("Apariciones: " + posiciones.Cantidad);
                    Console.WriteLine("Posiciones: " + posiciones.ToString(100));
                }
                MiListaEnlazada.MostrarTiempo(cronometro);
                break;
            }
        case 12:
        case 13:
        case 14:
            {
                if (lista.EstaVacia) { Console.WriteLine("La lista está vacía."); break; }
                if (lista.Cantidad > 50000)
                    Console.WriteLine("Aviso: con " + lista.Cantidad + " elementos esto puede tardar MUCHO (minutos u horas). No cierres la ventana.");

                Console.WriteLine("Antes:   " + lista.ToString(20));
                Stopwatch cronometro = Stopwatch.StartNew();

                if (opcion == 12) lista.OrdenarBurbuja();
                else if (opcion == 13) lista.OrdenarSeleccion();
                else lista.OrdenarInsercion();

                cronometro.Stop();
                Console.WriteLine("Después: " + lista.ToString(20));
                MiListaEnlazada.MostrarTiempo(cronometro);
                break;
            }
        case 15:
            Console.WriteLine("Fin del programa.");
            break;
        default:
            Console.WriteLine("Opción no válida.");
            break;
    }
} while (opcion != 15);


// Lee un número entero y vuelve a preguntar si escriben algo inválido
static int LeerEntero(string mensaje)
{
    int numero;
    Console.Write(mensaje);
    while (!int.TryParse(Console.ReadLine(), out numero))
    {
        Console.Write("Escribe un número entero válido: ");
    }
    return numero;
}

// Muestra la lista; si es muy grande pregunta antes de imprimirla completa
static void MostrarLista(MiListaEnlazada lista)
{
    if (lista.Cantidad > 1000)
    {
        Console.Write("La lista tiene " + lista.Cantidad + " elementos. ¿Mostrarla completa? (s/n): ");
        string respuesta = Console.ReadLine();
        if (respuesta == "s" || respuesta == "S")
            Console.WriteLine(lista.ToString());
        else
            Console.WriteLine(lista.ToString(100));
    }
    else
    {
        Console.WriteLine(lista.ToString());
    }
}