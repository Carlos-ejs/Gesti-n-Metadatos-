namespace GestionMetadatosImagen
{
    public class ListaEnlazadaMetadatos
    {
        public Nodo Cabeza { get; set; }

        // 1. Inserción al Inicio
        public void InsertarInicio(ImagenInfo info)
        {
            Nodo nuevo = new Nodo(info);
            nuevo.Siguiente = Cabeza;
            Cabeza = nuevo;
        }

        // 2. Inserción al Final
        public void InsertarFinal(ImagenInfo info)
        {
            Nodo nuevo = new Nodo(info);
            if (Cabeza == null) { Cabeza = nuevo; return; }

            Nodo actual = Cabeza;
            while (actual.Siguiente != null) { actual = actual.Siguiente; }
            actual.Siguiente = nuevo;
        }

        // 3. Inserción al Medio 
        public void InsertarMedio(ImagenInfo info)
        {
            if (Cabeza == null) { InsertarInicio(info); return; }

            Nodo nuevo = new Nodo(info);
            nuevo.Siguiente = Cabeza.Siguiente;
            Cabeza.Siguiente = nuevo;
        }

        // 4. Búsqueda por nombre
        public ImagenInfo Buscar(string nombre)
        {
            Nodo actual = Cabeza;
            while (actual != null)
            {
                if (actual.Informacion.Nombre.ToLower() == nombre.ToLower())
                    return actual.Informacion;
                actual = actual.Siguiente;
            }
            return null;
        }

        // 5. Eliminación
        public bool Eliminar(string nombre)
        {
            if (Cabeza == null) return false;

            if (Cabeza.Informacion.Nombre == nombre)
            {
                Cabeza = Cabeza.Siguiente;
                return true;
            }

            Nodo actual = Cabeza;
            while (actual.Siguiente != null && actual.Siguiente.Informacion.Nombre != nombre)
            {
                actual = actual.Siguiente;
            }

            if (actual.Siguiente != null)
            {
                actual.Siguiente = actual.Siguiente.Siguiente;
                return true;
            }
            return false;
        }
    }
}