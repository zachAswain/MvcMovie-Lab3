using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;

namespace MvcMovie.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<MvcMovieContext>>()))
        {
            // Look for any movies.
            if (!context.Movie.Any())
            {
                context.Movie.AddRange(
                new Movie
                {
                    Title = "When Harry Met Sally",
                    ReleaseDate = DateTime.Parse("1989-2-12"),
                    Genre = "Romantic Comedy",
                    Price = 7.99M,
                    Rating = "PG"
                },
                new Movie
                {
                    Title = "Ghostbusters ",
                    ReleaseDate = DateTime.Parse("1984-3-13"),
                    Genre = "Comedy",
                    Price = 8.99M,
                    Rating = "PG"
                },
                new Movie
                {
                    Title = "Ghostbusters 2",
                    ReleaseDate = DateTime.Parse("1986-2-23"),
                    Genre = "Comedy",
                    Price = 9.99M,
                    Rating = "PG"
                },
                new Movie
                {
                    Title = "Rio Bravo",
                    ReleaseDate = DateTime.Parse("1959-4-15"),
                    Genre = "Western",
                    Price = 3.99M,
                    Rating = "PG"
                });
            }

            if (!context.Movie.Any(m => m.Title == "Groundhog Day"))
            {
                context.Movie.AddRange(
                new Movie
                {
                    Title = "Groundhog Day",
                    ReleaseDate = DateTime.Parse("1993-2-12"),
                    Genre = "Comedy",
                    Price = 6.99M,
                    Rating = "PG"
                },
                new Movie
                {
                    Title = "Unforgiven",
                    ReleaseDate = DateTime.Parse("1992-8-7"),
                    Genre = "Western",
                    Price = 5.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "Tombstone",
                    ReleaseDate = DateTime.Parse("1993-12-25"),
                    Genre = "Western",
                    Price = 4.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "Die Hard",
                    ReleaseDate = DateTime.Parse("1988-7-15"),
                    Genre = "Action",
                    Price = 7.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "Speed",
                    ReleaseDate = DateTime.Parse("1994-6-10"),
                    Genre = "Action",
                    Price = 6.99M,
                    Rating = "R"
                },
                new Movie
                {
                    Title = "Top Gun",
                    ReleaseDate = DateTime.Parse("1986-5-16"),
                    Genre = "Action",
                    Price = 5.99M,
                    Rating = "PG"
                },
                new Movie
                {
                    Title = "Airplane!",
                    ReleaseDate = DateTime.Parse("1980-7-2"),
                    Genre = "Comedy",
                    Price = 5.99M,
                    Rating = "PG"
                },
                new Movie
                {
                    Title = "The Magnificent Seven",
                    ReleaseDate = DateTime.Parse("1960-10-23"),
                    Genre = "Western",
                    Price = 4.99M,
                    Rating = "PG"
                },
                new Movie
                {
                    Title = "Lethal Weapon",
                    ReleaseDate = DateTime.Parse("1987-3-6"),
                    Genre = "Action",
                    Price = 6.99M,
                    Rating = "R"
                });
            }

            if (!context.AppUser.Any())
            {
                context.AppUser.AddRange(
                new AppUser { Name = "Buttery Bob" },
                new AppUser { Name = "Snack Break Steve" },
                new AppUser { Name = "Couch Potato Carl" });
            }

            context.SaveChanges();

            if (!context.UserRating.Any())
            {
                var bob   = context.AppUser.First(u => u.Name == "Buttery Bob");
                var steve = context.AppUser.First(u => u.Name == "Snack Break Steve");
                var carl  = context.AppUser.First(u => u.Name == "Couch Potato Carl");

                var ghostbusters     = context.Movie.First(m => m.Title == "Ghostbusters ");
                var ghostbusters2    = context.Movie.First(m => m.Title == "Ghostbusters 2");
                var groundhogDay     = context.Movie.First(m => m.Title == "Groundhog Day");
                var airplane         = context.Movie.First(m => m.Title == "Airplane!");
                var rioBravo         = context.Movie.First(m => m.Title == "Rio Bravo");
                var unforgiven       = context.Movie.First(m => m.Title == "Unforgiven");
                var tombstone        = context.Movie.First(m => m.Title == "Tombstone");
                var magnificentSeven = context.Movie.First(m => m.Title == "The Magnificent Seven");
                var dieHard          = context.Movie.First(m => m.Title == "Die Hard");
                var speed            = context.Movie.First(m => m.Title == "Speed");
                var topGun           = context.Movie.First(m => m.Title == "Top Gun");
                var lethalWeapon     = context.Movie.First(m => m.Title == "Lethal Weapon");

                context.UserRating.AddRange(
                    new UserRating { UserId = bob.Id,   MovieId = ghostbusters.Id,     Stars = 5 },
                    new UserRating { UserId = bob.Id,   MovieId = ghostbusters2.Id,    Stars = 4 },
                    new UserRating { UserId = bob.Id,   MovieId = tombstone.Id,        Stars = 5 },
                    new UserRating { UserId = bob.Id,   MovieId = topGun.Id,           Stars = 4 },

                    new UserRating { UserId = steve.Id, MovieId = rioBravo.Id,         Stars = 5 },
                    new UserRating { UserId = steve.Id, MovieId = unforgiven.Id,       Stars = 4 },
                    new UserRating { UserId = steve.Id, MovieId = groundhogDay.Id,     Stars = 4 },
                    new UserRating { UserId = steve.Id, MovieId = lethalWeapon.Id,     Stars = 3 },

                    new UserRating { UserId = carl.Id,  MovieId = dieHard.Id,          Stars = 5 },
                    new UserRating { UserId = carl.Id,  MovieId = speed.Id,            Stars = 4 },
                    new UserRating { UserId = carl.Id,  MovieId = airplane.Id,         Stars = 3 },
                    new UserRating { UserId = carl.Id,  MovieId = magnificentSeven.Id, Stars = 2 }
                );
            }

            context.SaveChanges();
        }
    }
}