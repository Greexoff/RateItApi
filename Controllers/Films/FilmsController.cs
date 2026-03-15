using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RateIt.Extensions;
using RateIt.Models.Database;
using RateIt.Models.DTO.FilmsDTO;
using RateIt.Models.DTO.ReviewsDTO;
using RateIt.Models.Entities;

namespace RateIt.Controllers.Films;

public class FilmsController : BaseController
{
    private readonly ILogger<FilmsController> _logger;
    private readonly AppDbContext _DbContext;
    public FilmsController(ILogger<FilmsController> logger, AppDbContext dbContext)
    {
        _logger = logger;
        _DbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllFilms(GetAllFilmsRequest? getAllFilmsRequest)
    {
        int page = getAllFilmsRequest?.Page ?? 1;
        int numberOfRecords = getAllFilmsRequest?.RecordsPerPage ?? 20;
        
        IQueryable<Film> query = _DbContext.Films
            .Include(f => f.Reviews)
            .Skip((page - 1) * numberOfRecords)
            .Take(numberOfRecords);

        if (getAllFilmsRequest != null)
        {
            if (!string.IsNullOrWhiteSpace(getAllFilmsRequest.TitleContains))
            {
                query = query.Where(f => f.Title.Contains(getAllFilmsRequest.TitleContains));
            }
        }
        var films = await query.ToArrayAsync();
        
        return Ok(films.Select(FilmToFilmResponse));
    }

    [HttpGet("{filmId}")]
    public async Task<IActionResult> GetFilmById(int filmId)
    {
        var film = await _DbContext.Films
            .Include(f => f.Reviews)
            .SingleOrDefaultAsync(f => f.FilmId == filmId);
        
        if (film == null)
        {
            return NotFound();
        }
        var filmResponse = FilmToFilmResponse(film);
        return Ok(filmResponse);
    }

    private static GetFilmResponse FilmToFilmResponse(Film film)
    {
        return new GetFilmResponse
        {
            Title = film.Title,
            Description = film.Description,
            Genre = film.Genre,
            Reviews = film.Reviews.Select(r => new GetReviewResponse
            {
                Comment = r.Comment,
                Rating = r.Rating,
            }).ToList()
        };
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateFilm(CreateFilmRequest createFilmRequest)
    {
        var newFilm = new Film
        {
            Title = createFilmRequest.Title!,
            Description = createFilmRequest.Description,
            Genre = createFilmRequest.Genre,
        };
        _DbContext.Films.Add(newFilm);
        await _DbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetFilmById), new {filmId = newFilm.FilmId}, newFilm);
    }

    [HttpPut("{filmId}")]
    public async Task<IActionResult> UpdateFilm(int filmId, UpdateFilmRequest updateFilmRequest)
    {
        _logger.LogInformation($"Updating film with id {filmId}");
        
        var existingFilm = await  _DbContext.Films.FindAsync(filmId);
        if (existingFilm == null)
        {
            _logger.LogWarning($"Film with id {filmId} was not found");
            
            return NotFound();
        }
        existingFilm.Description = updateFilmRequest.Description;
        existingFilm.Genre = updateFilmRequest.Genre;

        try
        { 
            await  _DbContext.SaveChangesAsync();
            return Ok(existingFilm);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error updating film with id {filmId}");
            return StatusCode(500, "Error occured while updating film");
        }
    }

    [HttpDelete("{filmId}")]
    public async Task<IActionResult> DeleteFilm(int filmId)
    {
        var film = await _DbContext.Films.FindAsync(filmId);
        if (film == null)
        {
            _logger.LogWarning($"Film with id {filmId} was not found");
            return NotFound();
        }
        _DbContext.Films.Remove(film);
        await _DbContext.SaveChangesAsync();
        
        _logger.LogInformation($"Film with id {filmId} was deleted");
        
        return NoContent();
        
    }
}