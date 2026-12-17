using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace NotesApi.Controllers;

[ApiController]
[Authorize]
[Route("notes")]
public class NotesController(AppDbContext db) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirst("sub")!.Value);

    private static NoteResponse ToDto(Note n) => new(n.Id, n.Content);

    private async Task<(Note? Note, IActionResult? Error)> FindOwned(int id)
    {
        var note = await db.Notes.FirstOrDefaultAsync(n => n.Id == id);
        if (note is null) return (null, NotFound());
        if (note.UserId != UserId) return (null, StatusCode(StatusCodes.Status403Forbidden));
        return (note, null);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<NoteResponse>>> GetAll() =>
        Ok(await db.Notes
            .Where(n => n.UserId == UserId)
            .OrderBy(n => n.Id)
            .Select(n => new NoteResponse(n.Id, n.Content))
            .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var (note, error) = await FindOwned(id);
        return error ?? Ok(ToDto(note!));
    }

    [HttpPost]
    public async Task<ActionResult<NoteResponse>> Create(NoteRequest req)
    {
        var note = new Note { Content = req.Content, UserId = UserId };
        db.Notes.Add(note);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = note.Id }, ToDto(note));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, NoteRequest req)
    {
        var (note, error) = await FindOwned(id);
        if (error is not null) return error;
        note!.Content = req.Content;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var (note, error) = await FindOwned(id);
        if (error is not null) return error;
        db.Notes.Remove(note!);
        await db.SaveChangesAsync();
        return NoContent();
    }
}