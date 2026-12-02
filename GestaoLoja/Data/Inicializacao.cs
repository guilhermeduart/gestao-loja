using GestaoLoja.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GestaoLoja.Data
{
    public static class Inicializacao
    {
        // Método que inicializa dados no banco de dados
        public static async Task SeedDataAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Garantir que o banco de dados está criado
            await context.Database.MigrateAsync();

            // Inicializar perfis de usuário (Roles)
            await SeedRolesAsync(roleManager);

            // Inicializar usuário administrador
            await SeedAdminUserAsync(userManager);

            // Inicializar categorias e produtos de exemplo
            await SeedCategoriasEProdutosAsync(context);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            if (!await roleManager.RoleExistsAsync("Administrador"))
            {
                await roleManager.CreateAsync(new IdentityRole("Administrador"));
            }

            if (!await roleManager.RoleExistsAsync("Funcionario"))
            {
                await roleManager.CreateAsync(new IdentityRole("Funcionario"));
            }
        }

        private static async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager)
        {
            if (await userManager.FindByEmailAsync("admin@quevistahoje.com") == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = "admin@quevistahoje.com",
                    Email = "admin@quevistahoje.com",
                    NomeCompleto = "Administrador",
                    Cargo = Cargo.Administrador,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(adminUser, "Admin@123");
                await userManager.AddToRoleAsync(adminUser, "Administrador");
            }
        }



        private static async Task SeedCategoriasEProdutosAsync(ApplicationDbContext context)
        {
            // Verifica se existem categorias, caso contrário, adiciona categorias e produtos de exemplo
            if (!context.Categorias.Any())
            {
                var categoria = new Categoria { Nome = "Roupas", Descricao = "Vestuário e acessórios" };
                var produto = new Produto
                {
                    Nome = "Camiseta Básica",
                    Preco = 19.99M,
                    Estoque = 50,
                    Categoria = categoria
                };

                context.Categorias.Add(categoria);
                context.Produtos.Add(produto);
                await context.SaveChangesAsync();
            }
        }
    }
}
