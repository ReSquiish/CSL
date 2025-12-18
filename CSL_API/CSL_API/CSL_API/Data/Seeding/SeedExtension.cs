namespace CSL_API.Data.Seeding
{
    public class SeedExtension
    {
        public static void Seed(CSLContext context)
        {
            context.Database.EnsureCreated();

            if (!context.Users.Any())
            {
                var hashPassword = BCrypt.Net.BCrypt.HashPassword("admin123!");
                context.Users.Add(new Data.Entities.User
                {
                    Username = "admin",
                    Password = hashPassword,
                    Role = "Admin"
                });
                context.SaveChanges();
            }

            if (!context.Types.Any())
            {
                context.Types.Add(new Entities.Type
                {
                    Name = "Public"
                });
                context.Types.Add(new Entities.Type
                {
                    Name = "Private"
                });
                context.SaveChanges();
            }

            if (!context.Languages.Any())
            {
                context.Languages.Add(new Entities.Language
                {
                    Name = "C#"
                });
                context.Languages.Add(new Entities.Language
                {
                    Name = "JavaScript"
                });
                context.Languages.Add(new Entities.Language
                {
                    Name = "C++"
                });
                context.SaveChanges();
            }

        }
    }
}

