namespace SistemaDeTarefas.Models
{
    public class UsuarioModel
    {
        public int Id { get; set; }

        // Obrigatórios
        public string Nome { get; set; } = null!;
        public string Email { get; set; } = null!;

        // Opcional
        public string? Descricao { get; set; }
    }
}
