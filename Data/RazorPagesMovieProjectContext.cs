using Microsoft.EntityFrameworkCore;

public class RazorPagesMovieProjectContext(DbContextOptions<RazorPagesMovieProjectContext> options) : DbContext(options)
{
    public DbSet<RazorPagesMovieProject.Models.Movie> Movie { get; set; } = default!;
}
