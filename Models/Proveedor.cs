namespace Practica8.Models
{
    public class Proveedor
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Contacto { get; set; } = string.Empty;

        public ICollection<Producto>? Productos { get; set; }
    }
}