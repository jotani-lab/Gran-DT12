using ProyectoCore.Models;
namespace ProyectoCore.Repositories.Interfaces;
public interface IRepoUsuario
{
    List<Usuario> ObtenerTodos();
    Usuario? ObtenerPorEmail(string email);
    Usuario? ObtenerPorNombreApellido(string nombre, string apellido);
    Usuario? ObtenerPorId(int id);
    int Crear(Usuario usuario);
    int BorrarPorId(Usuario usuario);
}
