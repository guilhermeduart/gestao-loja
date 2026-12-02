namespace GestaoLoja.Entities
{
    public class ModoEntrega
    {
        public int Id { get; set; }
        public string TipoEntrega { get; set; } = string.Empty;
        public decimal Custo { get; set; }

        // Relação com Produto
        public ICollection<Produto> Produtos { get; set; }
    }
}
