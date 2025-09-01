using BibliotecaMVC.Models;      
using Microsoft.EntityFrameworkCore; 

namespace BibliotecaMVC.Data
{
    // hereda de dbcontext
    public class BibliotecaContext : DbContext
    {
        // Constructor que jala las opciones de conexion
        public BibliotecaContext(DbContextOptions<BibliotecaContext> options) : base(options)
        {
        }

        // dbset tablas

        public DbSet<Libro> Libros { get; set; }   
        public DbSet<Autor> Autores { get; set; }      
        public DbSet<Categoria> Categorias { get; set; } 
    }
}
