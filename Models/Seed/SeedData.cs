using RateIt.Models.Database;
using RateIt.Models.Entities;

namespace RateIt.Models.Seed;

public static class SeedData
{
    public static void Seed(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<AppDbContext>();
        if (!context.Films.Any())
        {
            context.Films.AddRange(
                new Film
                {
                    Title = "Star Wars",
                    Description = "War in space.",
                    Genre = "Epic Space Opera",
                    Reviews = new List<Review>
                    {
                        new Review
                        {
                            Rating = 5,
                            Comment = "Great movie."
                        },
                        new Review
                        {
                            Rating = 1,
                            Comment = "Awful movie."
                        }
                    },
                }, new Film
                {
                    Title = "Harry Potter",
                    Description = "Pure magic.",
                    Genre = "Fantasy",
                    Reviews = new List<Review>
                    {
                        new Review
                        {
                            Rating = 5,
                            Comment = "Great movie."
                        },
                        new Review
                        {
                            Rating = 5,
                            Comment = "Incredible."
                        }
                    },
                });
            context.SaveChanges();
        }
    }
}