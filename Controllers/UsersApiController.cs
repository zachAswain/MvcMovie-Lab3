using Microsoft.AspNetCore.Mvc;
using MvcMovie.Data;
using MvcMovie.Services;

namespace MvcMovie.Controllers;

[ApiController]
[Route("api/users")]
public class UsersApiController : ControllerBase
{
    private readonly MvcMovieContext _context;

    public UsersApiController(MvcMovieContext context)
    {
        _context = context;
    }

    [HttpGet("{id}/recommendations")]
    public async Task<IActionResult> GetRecommendations(int id)
    {
        var result = await RecommendationService.GetRecommendationsAsync(_context, id);
        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }
}