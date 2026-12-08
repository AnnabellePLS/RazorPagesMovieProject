using Microsoft.EntityFrameworkCore;

namespace RazorPagesMovieProject.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new RazorPagesMovieProjectContext(
                serviceProvider.GetRequiredService<
                    DbContextOptions<RazorPagesMovieProjectContext>>()))
            {
                if (context == null || context.Movie == null)
                {
                    throw new ArgumentNullException("Null RazorPagesMovieProjectContext");
                }

                if (context.Movie.Any())
                {
                    return;
                }

                context.Movie.AddRange(
                    new Movie
                    {
                        Title = "When Harry Met Sally",
                        ReleaseDate = DateTime.Parse("1989-2-12"),
                        Genre = "Romantic Comedy",
                        Rating = "R",
                        Price = 7.99M
                    },
                    new Movie
                    {
                        Title = "Ghostbusters ",
                        ReleaseDate = DateTime.Parse("1984-3-13"),
                        Genre = "Comedy",
                        Rating = "PG",
                        Price = 8.99M
                    },
                    new Movie
                    {
                        Title = "Ghostbusters 2",
                        ReleaseDate = DateTime.Parse("1986-2-23"),
                        Genre = "Comedy",
                        Rating = "PG",
                        Price = 9.99M
                    },
                    new Movie
                    {
                        Title = "Rio Bravo",
                        ReleaseDate = DateTime.Parse("1959-4-15"),
                        Genre = "Western",
                        Rating = "NR",
                        Price = 3.99M
                    },
                    // BONUS MOVIE: Change this 5th movie to any movie you like!
                    new Movie
                    {
                        Title = "The Princess Bride",
                        ReleaseDate = DateTime.Parse("1987-9-25"),
                        Genre = "Fantasy",
                        Rating = "PG",
                        Price = 9.99M
                    }
                );
                context.SaveChanges();
            }
        }
    }
}