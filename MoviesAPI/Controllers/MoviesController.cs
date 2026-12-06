using Dapper;
using Microsoft.AspNetCore.Mvc;
using MoviesAPI.DTOs;
using System.Data;

namespace MoviesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IDbConnection _db;

        public MoviesController(IDbConnection db)
        {
            _db = db;
        }

        // GET: api/movies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Movie>>> GetAllMovies()
        {
            var sql = @"
                SELECT *
                FROM Movie";

            var movies = await _db.QueryAsync<Movie>(sql);

            return Ok(movies);
        }

        //sort movies by id's and reviews
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovie(int id)
        {
            var movieSql = @"
                SELECT
                    Id,
                    Title,
                    Synopsis,
                    Runtime,
                    ReleaseDate,
                    ImageUrl
                FROM Movie
                WHERE Id = @Id";

            var movie = await _db.QueryFirstOrDefaultAsync<Details>(movieSql, new { Id = id });

            if (movie == null)
            {
                return NotFound();
            }

            var reviewSql = @"
                SELECT
                    Description,
                    Rating,
                    CreatedBy
                FROM CriticReview
                WHERE MovieId = @Id
                AND IsPublished = 1";

            var reviews = await _db.QueryAsync<Reviews>(
                reviewSql,
                new { Id = id });

            movie.Reviews = reviews.ToList();

            return Ok(movie);
        }
    }
}