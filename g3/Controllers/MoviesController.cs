using Microsoft.AspNetCore.Mvc;
using g3.Models;
using System.Collections.Generic;
using System.Linq;

namespace g3.Controllers
{
    public class MoviesController : Controller
    {
        // Sample movies list (later you can fetch from DB)
        private static List<Movie> _movies = new List<Movie>
        {
            new Movie { Id = 1, Title = "Edge of Tomorrow", Genre = "Sci-Fi / Action", ReleaseYear = 2014, Rating = 8.0,
                Cast = "Tom Cruise, Emily Blunt, Bill Paxton",
                Synopsis = "A soldier fighting aliens relives the same day every time he dies."
            },
            new Movie { Id = 2, Title = "Inception", Genre = "Thriller / Sci-Fi", ReleaseYear = 2010, Rating = 8.8,
                Cast = "Leonardo DiCaprio, Joseph Gordon-Levitt, Ellen Page",
                Synopsis = "A thief enters people's dreams to steal secrets and is tasked with planting an idea instead."
            },
            new Movie { Id = 3, Title = "Interstellar", Genre = "Adventure / Drama", ReleaseYear = 2014, Rating = 8.6,
                Cast = "Matthew McConaughey, Anne Hathaway, Jessica Chastain",
                Synopsis = "Explorers travel through a wormhole in space in search of a new home for humanity."
            },
            new Movie { Id = 4, Title = "Mad Max: Fury Road", Genre = "Action", ReleaseYear = 2015, Rating = 8.1,
                Cast = "Tom Hardy, Charlize Theron, Nicholas Hoult",
                Synopsis = "In a desert wasteland, rebels rise against a tyrant with the help of Max."
            }
        };

        public IActionResult Index()
        {
            return View(_movies);
        }

        public IActionResult Details(int id)
        {
            var movie = _movies.FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }
    }
}
