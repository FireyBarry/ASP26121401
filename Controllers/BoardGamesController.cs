
using ASP26121401.Data;
using ASP26121401.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace ASP26121401.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BoardGamesController : Controller
{
    private readonly ApplicationDbContext _context;

    public BoardGamesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: BOARDGAMES
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BoardGame>>> GetBoardGames()    
    {
        return await _context.BoardGames.OrderBy(t => t.Title).ToListAsync();
    }

    // GET: BOARDGAMES/Details/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BoardGame>> GetBoardGame(int id)
    {
        var boardgame = await _context.BoardGames.FindAsync(id);

        if (boardgame == null) return NotFound();

        return boardgame;
    }

    [HttpGet("players/{count:int}")]
    public async Task<ActionResult<IEnumerable<BoardGame>>> GetBoardGameForPlayers(int count)
    {
        return await _context.BoardGames.Where(t => t.IsAvailable && t.MinPlayers <= count && count <= t.MaxPlayers)
            .OrderBy(t => t.PlayingTime)
            .ThenBy(t => t.Title)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<BoardGame>> PutBoardGame(CreateBoardGameDTO dto)
    {
        var boardgame = new BoardGame
        {
            Title = dto.Title,
            Publisher = dto.Publisher,
            MinPlayers = dto.MinPlayers,
            MaxPlayers = dto.MaxPlayers,
            PlayingTime = dto.PlayingTime,
            MinAge = dto.MinAge,
            IsAvailable = true
        };

        _context.BoardGames.Add(boardgame);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetBoardGame), new { id = boardgame.Id}, boardgame);
    }

    // PUT 

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutGameBoard(int id, UpdateBoardGameDTO dto)
    {
        var boardgame = await _context.BoardGames.FindAsync(id);

        if (boardgame == null)
        {
            return NotFound();
        }

        boardgame.Title = dto.Title;
        boardgame.Publisher = dto.Publisher;
        boardgame.MinPlayers = dto.MinPlayers;
        boardgame.MaxPlayers = dto.MaxPlayers;
        boardgame.PlayingTime = dto.PlayingTime;
        boardgame.MinAge = dto.MinAge;
        boardgame.IsAvailable = dto.IsAvailable;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBoardGame(int id)
    {
        var boardgame = await _context.BoardGames.FindAsync(id);

        if (boardgame == null) return NotFound();

        _context.BoardGames.Remove(boardgame);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
