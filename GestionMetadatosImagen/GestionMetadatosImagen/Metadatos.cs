using System;

namespace GestionMetadatosImagen
{
    // información
    public class ImagenInfo
    {
        public string Nombre { get; set; }
        public string Formato { get; set; }
        public string Tamaño { get; set; }

        public override string ToString()
        {
            return $"{Nombre} ({Formato}) - {Tamaño}";
        }
    }

    // Nodo 
    public class Nodo
    {
        public ImagenInfo Informacion { get; set; } 
        public Nodo Siguiente { get; set; }         

        public Nodo(ImagenInfo info)
        {
            Informacion = info;
            Siguiente = null;
        }
    }
}