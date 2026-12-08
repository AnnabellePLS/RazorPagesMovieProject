using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPagesMovieProject.Models;

namespace RazorPagesMovieProject.Pages.MoviePages;

public class IndexModel : PageModel
{
    private readonly RazorPagesMovieProjectContext _context;

    public IndexModel(RazorPagesMovieProjectContext context)
    {
        _context = context;
    }

    public IList<Movie> Movie { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Movie = await _context.Movie.ToListAsync();
    }
}
