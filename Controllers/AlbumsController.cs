// usings
using System.Collections.Generic; // for List<T>
using System.Text.Json; // for JSON serialization
using AlbumsApi.Classes; // Serializer and Album Classes
using Microsoft.AspNetCore.Mvc;

namespace AlbumsApi.Controllers;

[ApiController]
[Route("api/albums")]
public class AlbumsController : ControllerBase
{
    private readonly List<Album> _albums;

    public AlbumsController()
    {
        // load album data from the JSON file on startup
        string filePath = "Data/albums.json";
        _albums = Serializer.DeserializeFromFile<List<Album>>(filePath) ?? [];
        // made it nullable
    }

    // 1. action method to get all albums
    [HttpGet]
    public ActionResult<List<Album>> GetAllAlbums()
    {
        if (_albums.Count == 0)
        {
            return NotFound("No albums found. Something is wrong."); // returns 404 NOT FOUND status code
        }
        return Ok(_albums); // 200 OK status code with the album list
    }

    // 2. get a single album by ID
    [HttpGet("{id}")]
    public ActionResult<Album> GetAlbumById(int id)
    {
        // use LINQ to find the album with the matching ID
        var searchedAlbum = _albums.FirstOrDefault(album => album.Id == id);

        if (searchedAlbum is null)
        {
            return NotFound("Specified album not found.."); // 404 not found
        }

        return Ok(searchedAlbum); // returns 200 OK with the album object
    }

    // 3. filter albums by genre

    [HttpGet("filter")]
    public ActionResult<List<Album>> GetAlbumByGenre(string? genre)
    {
        var query = _albums.AsQueryable();

        if (!string.IsNullOrEmpty(genre))
        {
            query = query.Where(a => a.Genre.Contains(genre, StringComparison.OrdinalIgnoreCase));
        }

        var results = query.ToList();

        if (results.Count == 0)
        {
            return NotFound("No albums found with matching genres.");
        }
        return Ok(results);
    }

    // 4. search albums by Artist or Title (Query String)
    [HttpGet("search")]
    public ActionResult<List<Album>> SearchByArtistOrTitle(string? term)
    {
        var query = _albums.AsQueryable();
        if (!string.IsNullOrEmpty(term))
        {
            query = query.Where(a =>
                a.Artist.Contains(term, StringComparison.OrdinalIgnoreCase)
                || a.AlbumTitle.Contains(term, StringComparison.OrdinalIgnoreCase)
            );
        }
        var results = query.ToList();

        if (results.Count == 0)
        {
            return NotFound("No albums found with those search parameters.");
        }
        return Ok(results);
    }
}
