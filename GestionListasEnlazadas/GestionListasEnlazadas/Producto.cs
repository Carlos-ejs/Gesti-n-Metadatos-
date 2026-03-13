namespace GestionListasEnlazadas
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Cantidad { get; set; }

        
        public override string ToString()
        {
            return $"ID: {Id} - {Nombre} (Cant: {Cantidad})";
        }
    }
}