using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinigi.Data;

public static class RoleSeeder
{
    public static async Task SeedRolesAsync(
        RoleManager<IdentityRole> roleManager)
    {
        string[] roller = { "Admin", "Veteriner", "Uye" };

        foreach (var rol in roller)
        {
            if (!await roleManager.RoleExistsAsync(rol))
            {
                var sonuc = await roleManager.CreateAsync(
                    new IdentityRole(rol));

                if (!sonuc.Succeeded)
                    throw new InvalidOperationException(
                        $"Rol olusturulamadi: {rol}");
            }
        }
    }
}