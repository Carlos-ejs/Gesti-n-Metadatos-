using System;

namespace GestionListasEnlazadas
{
    // caja
    public class Nodo
    {
        public Producto Dato { get; set; }
        public Nodo Siguiente { get; set; }

        public Nodo(Producto producto)
        {
            Dato = producto;
            Siguiente = null;
        }
    }

    public class MiLista
    {
        public Nodo Cabeza { get; set; }

        // 1. inicio
        public void InsertarInicio(Producto p)
        {
            Nodo nuevo = new Nodo(p);
            nuevo.Siguiente = Cabeza;
            Cabeza = nuevo;
        }

        // 2. Insertar al final
        public void InsertarFinal(Producto p)
        {
            Nodo nuevo = new Nodo(p);
            if (Cabeza == null) { Cabeza = nuevo; return; }
            Nodo actual = Cabeza;
            while (actual.Siguiente != null) actual = actual.Siguiente;
            actual.Siguiente = nuevo;
        }

        // 3. medio
        public void InsertarMedio(Producto p)
        {
            if (Cabeza == null) { InsertarInicio(p); return; }
            Nodo nuevo = new Nodo(p);
            nuevo.Siguiente = Cabeza.Siguiente;
            Cabeza.Siguiente = nuevo;
        }

        // 4. Buscar un registro por ID
        public Producto Buscar(int id)
        {
            Nodo actual = Cabeza;
            while (actual != null)
            {
                if (actual.Dato.Id == id) return actual.Dato;
                actual = actual.Siguiente;
            }
            return null;
        }

        // 5. Eliminar un elemento por ID
        public bool Eliminar(int id)
        {
            if (Cabeza == null) return false;
            if (Cabeza.Dato.Id == id) { Cabeza = Cabeza.Siguiente; return true; }

            Nodo actual = Cabeza;
            while (actual.Siguiente != null && actual.Siguiente.Dato.Id != id)
                actual = actual.Siguiente;

            if (actual.Siguiente != null)
            {
                actual.Siguiente = actual.Siguiente.Siguiente;
                return true;
            }
            return false;
        }
    }
}