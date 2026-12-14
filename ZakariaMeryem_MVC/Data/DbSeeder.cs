using Microsoft.AspNetCore.Identity;
using ZakariaMeryem_MVC.Entity;

namespace ZakariaMeryem_MVC.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // 1. Créer les rôles Admin et User
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // 2. Créer un compte Admin par défaut : admin@chatbot.ma / Admin123!
            var adminEmail = "admin@chatbot.ma";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Administrateur Principal",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, "Admin123!");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }

            // 3. Créer 3 Assistants IA par défaut
            if (!context.AssistantBots.Any())
            {
                var botDev = new AssistantBot
                {
                    Name = "Expert .NET & C#",
                    Description = "Assistant spécialisé en développement ASP.NET Core MVC et SQL Server.",
                    SystemPrompt = "Tu es un architecte logiciel senior spécialisé en .NET 8/10, C#, ASP.NET Core MVC et Entity Framework Core. Réponds de façon claire et structurée en français."
                };
                var botRedac = new AssistantBot
                {
                    Name = "Assistant Rédaction & Pro",
                    Description = "Aide à la rédaction d'emails, rapports, synthèses et cahiers des charges.",
                    SystemPrompt = "Tu es un assistant professionnel expert en communication écrite, synthèse et gestion de projet."
                };
                var botTuteur = new AssistantBot
                {
                    Name = "Tuteur Pédagogique",
                    Description = "Explique des concepts complexes simplement avec des exemples concrets.",
                    SystemPrompt = "Tu es un professeur bienveillant et pédagogue qui explique étape par étape avec des exemples clairs."
                };

                context.AssistantBots.AddRange(botDev, botRedac, botTuteur);
                await context.SaveChangesAsync();

                context.PromptTemplates.AddRange(
                    new PromptTemplate { Title = "Expliquer le pattern MVC", PromptText = "Peux-tu m'expliquer simplement le fonctionnement de l'architecture MVC dans ASP.NET Core ?", AssistantBotId = botDev.Id },
                    new PromptTemplate { Title = "Corriger une requête LINQ", PromptText = "Comment optimiser une requête Entity Framework Core avec Include() ?", AssistantBotId = botDev.Id },
                    new PromptTemplate { Title = "Rédiger un email pro", PromptText = "Rédige un email professionnel pour présenter l'avancement d'un projet.", AssistantBotId = botRedac.Id }
                );
            }

            // 4. Créer des Tags par défaut (Relation N-N)
            if (!context.Tags.Any())
            {
                context.Tags.AddRange(
                    new Tag { Name = "Développement", ColorHex = "#198754" },
                    new Tag { Name = "Urgent", ColorHex = "#dc3545" },
                    new Tag { Name = "Études", ColorHex = "#0d6efd" },
                    new Tag { Name = "Travail", ColorHex = "#6f42c1" }
                );
            }

            await context.SaveChangesAsync();
        }
    }
}
