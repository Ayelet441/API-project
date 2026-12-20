using Entities;
using Microsoft.Extensions.DependencyInjection;
using Repository.Models;

namespace IntegrationTests.Infrastructure
{
    // Runs once for all integration tests: builds a fresh test database and seeds known data.
    public class DatabaseFixture : IAsyncLifetime
    {
        public CustomWebApplicationFactory Factory { get; } = new();

        public async Task InitializeAsync()
        {
            using IServiceScope scope = Factory.Services.CreateScope();
            MyStorContext dbContext = scope.ServiceProvider.GetRequiredService<MyStorContext>();

            // The project has no migrations, so the schema is created from MyStorContext's model.
            await dbContext.Database.EnsureDeletedAsync();
            await dbContext.Database.EnsureCreatedAsync();

            await SeedAsync(dbContext);
        }

        private static async Task SeedAsync(MyStorContext dbContext)
        {
            Category office = new() { CategoryName = SeedData.OfficeCategoryName };
            Category toys = new() { CategoryName = SeedData.ToysCategoryName };
            dbContext.Categories.AddRange(office, toys);

            dbContext.Products.AddRange(
                new Product { ProductName = SeedData.PenProductName, Price = SeedData.PenPrice, Category = office, Qantity = SeedData.PenStock, Description = "Blue pen", ImageName = "pen.png" },
                new Product { ProductName = SeedData.BallProductName, Price = SeedData.BallPrice, Category = toys, Qantity = SeedData.BallStock, Description = "Red ball", ImageName = "ball.png" });

            dbContext.Users.Add(new User
            {
                Email = SeedData.UserEmail,
                FirstName = SeedData.UserFirstName,
                LastName = SeedData.UserLastName,
                Password = SeedData.UserPassword
            });

            await dbContext.SaveChangesAsync();
        }

        public async Task DisposeAsync()
        {
            await Factory.DisposeAsync();
        }
    }

    [CollectionDefinition(Name)]
    public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
    {
        public const string Name = "Database";
    }
}
