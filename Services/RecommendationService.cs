using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;
using MvcMovie.Models;

namespace MvcMovie.Services;

public static class RecommendationService
{
    public static async Task<RecommendationResult?> GetRecommendationsAsync(MvcMovieContext context, int userId)
    {
        var user = await context.AppUser.FindAsync(userId);
        if (user == null)
        {
            return null;
        }

        var result = new RecommendationResult
        {
            UserId = user.Id,
            UserName = user.Name ?? ""
        };

        var userRatings = await context.UserRating
            .Where(r => r.UserId == userId)
            .Include(r => r.Movie)
            .ToListAsync();

        if (userRatings.Count == 0)
        {
            return result;
        }

        result.FavoriteGenre = userRatings
            .GroupBy(r => r.Movie!.Genre)
            .OrderByDescending(g => g.Count())
            .First()
            .Key;

        var ratedMovieIds = userRatings.Select(r => r.MovieId).ToList();

        var candidates = await context.Movie
            .Where(m => m.Genre == result.FavoriteGenre && !ratedMovieIds.Contains(m.Id))
            .ToListAsync();

        var candidateIds = candidates.Select(m => m.Id).ToList();

        var candidateRatings = await context.UserRating
            .Where(r => candidateIds.Contains(r.MovieId))
            .ToListAsync();

        result.Movies = candidates
            .Select(m => new RecommendedMovie
            {
                Title = m.Title ?? "",
                AverageStars = candidateRatings
                    .Where(r => r.MovieId == m.Id)
                    .Select(r => r.Stars)
                    .DefaultIfEmpty(0)
                    .Average()
            })
            .OrderByDescending(m => m.AverageStars)
            .Take(2)
            .ToList();

        return result;
    }
}