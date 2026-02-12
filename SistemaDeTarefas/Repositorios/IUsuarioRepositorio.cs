using SistemaDeTarefas.Models;

namespace SistemaDeTarefas.Repositorios
{
    public interface IUsuarioRepositorio
    {
        Task<List<UsuarioModel>> BucarTodosUsuarios();
        Task<UsuarioModel> buscarPorId (int id);
        Task<UsuarioModel> Adicionar(UsuarioModel usuario);
        Task<UsuarioModel> Atualizar(UsuarioModel usuario, int id);
        Task<bool> Apagar(int id);
    }
}