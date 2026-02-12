namespace SistemaDeTarefas.Models
{
    public class CompraModel
    {
        public int Id { get; set; }

        public int UsuarioId { get; set; }
        public UsuarioModel? Usuario { get; set; } // 👈 opcional

        public string Produto { get; set; }
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
    }

}

