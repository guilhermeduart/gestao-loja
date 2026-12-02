namespace GestaoLoja.Entities
{
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
        public int CategoriaId { get; set; }

        // Relação com Categoria
        public Categoria Categoria { get; set; }

        // Relação com ModoEntrega
        public ICollection<ModoEntrega> ModosEntrega { get; set; }
    }
}
