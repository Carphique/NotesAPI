using Microsoft.AspNetCore.Mvc;
using NotesAPI.DTO;
using NotesAPI.Interfaces;

namespace NotesAPI.Controllers
{
    [ApiController]
    [Route("api/notes")]
    public class NotesController : ControllerBase
    {
        private readonly INoteService _noteService;

        public NotesController(INoteService noteService)
        {
            _noteService = noteService;
        }

        [HttpPost]
        public IActionResult CreateNote([FromBody] CreateNoteDTO dto)
        {
            var note = _noteService.CreateNote(dto);

            return Ok(note);
        }

        [HttpGet]
        public IActionResult GetAllNotes()
        {
            var notes = _noteService.GetAllNotes();

            return Ok(notes);
        }

        [HttpGet("{id}")]
        public IActionResult GetNoteById(Guid id)
        {
            var note = _noteService.GetNoteById(id);

            return Ok(note);
        }
    }
}