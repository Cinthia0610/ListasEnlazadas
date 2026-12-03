using System;
using System.Diagnostics;
using System.Text;

public class MiListaEnlazada
{
    private Nodo _inicio;
    private Nodo _fin;
    private int _cantidad;

    public bool EstaVacia
    {
        get { return _cantidad == 0; }
    }

    public int Cantidad
    {
        get { return _cantidad; }
    }

    public MiListaEnlazada()
    {
        _inicio = null;
        _fin = null;
        _cantidad = 0;
    }

    // GESTIÓN DE DATOS

    // 1. Agrega un elemento al final de la lista
    public void Agregar(int valor)
    {
        Nodo nuevo = new Nodo(valor);

        if (EstaVacia)
        {
            _inicio = nuevo;
            _fin = nuevo;
        }
        else
        {
            _fin.Siguiente = nuevo;
            _fin = nuevo;
        }
        _cantidad++;
    }

    // Recorre la lista hasta la posición indicada y devuelve ese nodo
    private Nodo ObtenerNodo(int posicion)
    {
        Nodo actual = _inicio;
        for (int i = 0; i < posicion; i++)
        {
            actual = actual.Siguiente;
        }
        return actual;
    }

    // 2. Inserta un elemento en una posición específica
    public bool Insertar(int posicion, int valor)
    {
        if (posicion < 0 || posicion > _cantidad)
            return false;

        if (posicion == _cantidad)
        {
            Agregar(valor);
            return true;
        }

        Nodo nuevo = new Nodo(valor);

        if (posicion == 0)
        {
            nuevo.Siguiente = _inicio;
            _inicio = nuevo;
        }
        else
        {
            Nodo anterior = ObtenerNodo(posicion - 1);
            nuevo.Siguiente = anterior.Siguiente;
            anterior.Siguiente = nuevo;
        }
        _cantidad++;
        return true;
    }

    // 3a. Elimina el elemento de una posición
    public bool EliminarPorPosicion(int posicion)
    {
        if (posicion < 0 || posicion >= _cantidad)
            return false;

        if (posicion == 0)
        {
            _inicio = _inicio.Siguiente;
            if (_inicio == null)
                _fin = null;
        }
        else
        {
            Nodo anterior = ObtenerNodo(posicion - 1);
            anterior.Siguiente = anterior.Siguiente.Siguiente;
            if (anterior.Siguiente == null)
                _fin = anterior;
        }
        _cantidad--;
        return true;
    }

    // 3b. Elimina la primera aparición de un valor
    public bool EliminarPorValor(int valor)
    {
        Nodo actual = _inicio;
        Nodo anterior = null;

        while (actual != null)
        {
            if (actual.Dato == valor)
            {
                if (anterior == null)
                    _inicio = actual.Siguiente;
                else
                    anterior.Siguiente = actual.Siguiente;

                if (actual == _fin)
                    _fin = anterior;

                _cantidad--;
                return true;
            }
            anterior = actual;
            actual = actual.Siguiente;
        }
        return false;
    }

    // 4. Cambia el valor de una posición
    public bool Cambiar(int posicion, int nuevoValor)
    {
        if (posicion < 0 || posicion >= _cantidad)
            return false;

        Nodo nodo = ObtenerNodo(posicion);
        nodo.Dato = nuevoValor;
        return true;
    }

    // Deja la lista vacía
    public void Vaciar()
    {
        _inicio = null;
        _fin = null;
        _cantidad = 0;
    }

    // 5. Llena la lista con valores aleatorios (reemplaza el contenido anterior)
    //    Con la misma semilla siempre se generan los mismos números,
    //    así los 3 ordenamientos se pueden comparar con los mismos datos.
    public void Llenar(int cantidad, int minimo, int maximo, int semilla)
    {
        Vaciar();
        Random aleatorio = new Random(semilla);
        for (int i = 0; i < cantidad; i++)
        {
            Agregar(aleatorio.Next(minimo, maximo + 1));
        }
    }

    // 6. Muestra el contenido completo de la lista
    public override string ToString()
    {
        return ToString(_cantidad);
    }

    // Muestra solo los primeros 'limite' elementos (útil con listas enormes)
    public string ToString(int limite)
    {
        if (EstaVacia)
            return "La lista está vacía.";

        StringBuilder texto = new StringBuilder();
        Nodo actual = _inicio;
        int contador = 0;

        while (actual != null && contador < limite)
        {
            texto.Append(actual.Dato);
            if (actual.Siguiente != null && contador < limite - 1)
                texto.Append(" → ");
            actual = actual.Siguiente;
            contador++;
        }

        if (_cantidad > limite)
            texto.Append(" ... (" + (_cantidad - limite) + " elementos más)");

        return texto.ToString();
    }

    // ANÁLISIS NUMÉRICO

    // 7. Determina si un número es par
    public bool EsPar(int numero)
    {
        return numero % 2 == 0;
    }

    // 8. Determina si un número es primo (solo prueba divisores hasta la raíz)
    public bool EsPrimo(int numero)
    {
        if (numero < 2) return false;
        if (numero == 2) return true;
        if (numero % 2 == 0) return false;

        for (int i = 3; (long)i * i <= numero; i += 2)
        {
            if (numero % i == 0)
                return false;
        }
        return true;
    }

    // 9. Devuelve una nueva lista con los números pares
    public MiListaEnlazada ObtenerPares()
    {
        MiListaEnlazada pares = new MiListaEnlazada();
        Nodo actual = _inicio;
        while (actual != null)
        {
            if (EsPar(actual.Dato))
                pares.Agregar(actual.Dato);
            actual = actual.Siguiente;
        }
        return pares;
    }

    // 10. Devuelve una nueva lista con los números primos
    public MiListaEnlazada ObtenerPrimos()
    {
        MiListaEnlazada primos = new MiListaEnlazada();
        Nodo actual = _inicio;
        while (actual != null)
        {
            if (EsPrimo(actual.Dato))
                primos.Agregar(actual.Dato);
            actual = actual.Siguiente;
        }
        return primos;
    }

    // BÚSQUEDAS 

    // 11. Búsqueda secuencial: devuelve la posición o -1 si no lo encuentra
    public int BusquedaSecuencial(int valor)
    {
        Nodo actual = _inicio;
        int posicion = 0;
        while (actual != null)
        {
            if (actual.Dato == valor)
                return posicion;
            actual = actual.Siguiente;
            posicion++;
        }
        return -1;
    }

    // 12. Búsqueda secuencial mejorada: además cuenta las comparaciones
    public int BusquedaSecuencialMejorada(int valor, out long comparaciones)
    {
        comparaciones = 0;
        Nodo actual = _inicio;
        int posicion = 0;
        while (actual != null)
        {
            comparaciones++;
            if (actual.Dato == valor)
                return posicion;
            actual = actual.Siguiente;
            posicion++;
        }
        return -1;
    }

    // 13. Busca todas las posiciones donde aparece el valor
    public MiListaEnlazada BuscarTodos(int valor)
    {
        MiListaEnlazada posiciones = new MiListaEnlazada();
        Nodo actual = _inicio;
        int posicion = 0;
        while (actual != null)
        {
            if (actual.Dato == valor)
                posiciones.Agregar(posicion);
            actual = actual.Siguiente;
            posicion++;
        }
        return posiciones;
    }

    // Muestra el tiempo de un cronómetro en minutos, segundos, milisegundos y nanosegundos
    public static void MostrarTiempo(Stopwatch cronometro)
    {
        double nanosegundos = cronometro.ElapsedTicks * (1_000_000_000.0 / Stopwatch.Frequency);
        Console.WriteLine("Tiempo:");
        Console.WriteLine("  Minutos:       " + cronometro.Elapsed.TotalMinutes.ToString("F6"));
        Console.WriteLine("  Segundos:      " + cronometro.Elapsed.TotalSeconds.ToString("F4"));
        Console.WriteLine("  Milisegundos:  " + cronometro.Elapsed.TotalMilliseconds.ToString("F2"));
        Console.WriteLine("  Nanosegundos:  " + nanosegundos.ToString("F0"));
    }

    // ORDENAMIENTOS 

    // 14. Burbuja: compara vecinos e intercambia los datos si están desordenados
    public void OrdenarBurbuja()
    {
        if (_cantidad < 2) return;

        bool huboCambio;
        Nodo limite = null; // a partir de aquí la lista ya está ordenada

        do
        {
            huboCambio = false;
            Nodo actual = _inicio;

            while (actual.Siguiente != limite)
            {
                if (actual.Dato > actual.Siguiente.Dato)
                {
                    int temporal = actual.Dato;
                    actual.Dato = actual.Siguiente.Dato;
                    actual.Siguiente.Dato = temporal;
                    huboCambio = true;
                }
                actual = actual.Siguiente;
            }
            limite = actual;
        } while (huboCambio);
    }

    // 15. Selección: busca el mínimo del resto y lo pone en su lugar
    public void OrdenarSeleccion()
    {
        Nodo i = _inicio;
        while (i != null && i.Siguiente != null)
        {
            Nodo minimo = i;
            Nodo j = i.Siguiente;

            while (j != null)
            {
                if (j.Dato < minimo.Dato)
                    minimo = j;
                j = j.Siguiente;
            }

            if (minimo != i)
            {
                int temporal = i.Dato;
                i.Dato = minimo.Dato;
                minimo.Dato = temporal;
            }
            i = i.Siguiente;
        }
    }

    // 16. Inserción: toma cada nodo y lo inserta en su lugar dentro de una lista ordenada
    public void OrdenarInsercion()
    {
        if (_cantidad < 2) return;

        Nodo inicioOrdenada = null;
        Nodo finOrdenada = null;
        Nodo actual = _inicio;

        while (actual != null)
        {
            Nodo siguiente = actual.Siguiente;

            if (inicioOrdenada == null || actual.Dato < inicioOrdenada.Dato)
            {
                // Va al principio
                actual.Siguiente = inicioOrdenada;
                inicioOrdenada = actual;
                if (finOrdenada == null)
                    finOrdenada = actual;
            }
            else if (actual.Dato >= finOrdenada.Dato)
            {
                // Va al final
                finOrdenada.Siguiente = actual;
                actual.Siguiente = null;
                finOrdenada = actual;
            }
            else
            {
                // Va en medio: se busca el nodo después del cual debe ir
                Nodo auxiliar = inicioOrdenada;
                while (auxiliar.Siguiente.Dato <= actual.Dato)
                    auxiliar = auxiliar.Siguiente;

                actual.Siguiente = auxiliar.Siguiente;
                auxiliar.Siguiente = actual;
            }
            actual = siguiente;
        }

        _inicio = inicioOrdenada;
        _fin = finOrdenada;
    }
}