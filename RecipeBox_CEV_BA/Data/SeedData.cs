using RecipeBox_CEV_BA.Models;

namespace RecipeBox_CEV_BA.Data;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        SeedCategories(context);
        SeedTags(context);

        context.SaveChanges();
    }

    private static void SeedCategories(ApplicationDbContext context)
    {
        if (context.Categories.Any())
        {
            return;
        }

        context.Categories.AddRange(
            new Category { Name = "Mic dejun" },
            new Category { Name = "Supe si ciorbe" },
            new Category { Name = "Feluri principale" },
            new Category { Name = "Salate" },
            new Category { Name = "Paste" },
            new Category { Name = "Desert" },
            new Category { Name = "Aperitive" },
            new Category { Name = "Bauturi" }
        );
    }

    private static void SeedTags(ApplicationDbContext context)
    {
        if (context.Tags.Any())
        {
            return;
        }

        context.Tags.AddRange(
            new Tag { Name = "vegetarian"},
            new Tag { Name = "vegan"},
            new Tag { Name ="fara gluten"},
            new Tag { Name = "proteic"},
            new Tag { Name = "rapid"},
            new Tag { Name = "de post"},
            new Tag { Name = "picant"},
            new Tag { Name = "sanatos"},
            new Tag { Name = "ieftin"},
            new Tag { Name = "pentru copii"},
            new Tag { Name = "la cuptor"}
        );
    }

}
