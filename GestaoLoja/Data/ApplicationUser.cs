using Microsoft.AspNetCore.Identity;

namespace GestaoLoja.Data
{
    public enum Cargo
    {
        Cliente,
        Funcionario,
        Administrador
    }
    public class ApplicationUser : IdentityUser
    {
        public string NomeCompleto { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public DateTime DataRegistro { get; set; } = DateTime.UtcNow;

        public Cargo Cargo { get; set; } = Cargo.Cliente;
    }

}
