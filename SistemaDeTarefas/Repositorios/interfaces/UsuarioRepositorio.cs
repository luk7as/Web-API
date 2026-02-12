using SistemaDeTarefas.Models;

namespace SistemaDeTarefas.Repositorios.interfaces
{
    public interface UsuarioRepositorio
    {
        Task<List<UsuarioModel>> BuscarTodosUsuarios();
        Task<UsuarioModel> BuscarPorId(int id);

        Task<UsuarioModel> Adiction(UsuarioModel usuario);

        Task<UsuarioModel> Atualizar(UsuarioModel usuario, int id);

        Task<bool> Apagar(int id);
    }
}
