using EntityFrameworkTestbed.Data;
using EntityFrameworkTestbed.Models;

namespace EntityFrameworkTestbed.Helper
{
    public static class Seeder
    {
        private static readonly string[] _dummyData = new[] { "Essen", "Tv", "Filme", "Books" };

        public static async Task SeedCategories(this ApplicationDbContext context)
        {
            if (context.Categories.Any())
                return;

            //List<Category> dataToSave = new List<Category>();

            //foreach (var category in _dummyData)
            //{
            //    Category temp = new() { Name = category };
            //    dataToSave.Add(temp);
            //    context.Add(temp);
            //}
            List<Category> dataToSave = _dummyData.Select(c => new Category() { Name = c }).ToList();
            await context.SaveChangesAsync();
        }
    }
}
