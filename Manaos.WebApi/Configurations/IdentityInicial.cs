using Manaos.Entities.MicrosoftIdentity;
using Microsoft.AspNetCore.Identity;

namespace Manaos.WebApi.Configurations
{
    // Carga inicial de roles y del usuario administrador
    public static class IdentityInicial
    {
        public const string RolAdministrador = "Administrador";
        public const string RolOperador = "Operador";

        public static async Task CrearRolesYAdministradorAsync(IServiceProvider services, IConfiguration configuration)
        {
            var roleManager = services.GetRequiredService<RoleManager<Role>>();
            var userManager = services.GetRequiredService<UserManager<User>>();

            foreach (var nombre in new[] { RolAdministrador, RolOperador })
            {
                if (!await roleManager.RoleExistsAsync(nombre))
                {
                    await roleManager.CreateAsync(new Role { Name = nombre });
                }
            }

            var administradores = await userManager.GetUsersInRoleAsync(RolAdministrador);
            if (administradores.Count == 0)
            {
                var seccion = configuration.GetSection("UsuarioAdministrador");
                var email = seccion["Email"];
                var password = seccion["Password"];
                if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
                {
                    var admin = await userManager.FindByEmailAsync(email);
                    if (admin is null)
                    {
                        admin = new User
                        {
                            Email = email,
                            UserName = email.Substring(0, email.IndexOf('@')),
                            Nombres = seccion["Nombres"] ?? "Administrador",
                            Apellidos = seccion["Apellidos"] ?? "",
                            EmailConfirmed = true
                        };
                        var creado = await userManager.CreateAsync(admin, password);
                        if (!creado.Succeeded)
                        {
                            throw new InvalidOperationException("No se pudo crear el usuario administrador: "
                                + string.Join(" ", creado.Errors.Select(e => e.Description)));
                        }
                    }
                    await userManager.AddToRoleAsync(admin, RolAdministrador);
                }
            }

            // Los usuarios sin ningún rol pasan a Operador
            foreach (var usuario in userManager.Users.ToList())
            {
                var roles = await userManager.GetRolesAsync(usuario);
                if (roles.Count == 0)
                {
                    await userManager.AddToRoleAsync(usuario, RolOperador);
                }
            }
        }
    }
}
