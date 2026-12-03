using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;
using MvcMovie.Models;
using MvcMovie.Services;

namespace MvcMovie.Controllers;

public class UsersController : Controller
{
    private readonly MvcMovieContext _context;

    public UsersController(MvcMovieContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.AppUser.ToListAsync());
    }

    public async Task<IActionResult> Recommend(int id)
    {
        var result = await RecommendationService.GetRecommendationsAsync(_context, id);
        if (result == null)
        {
            return NotFound();
        }

        return View(result);
    }
}