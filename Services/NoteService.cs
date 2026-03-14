using NotesAPI.DTO;
using NotesAPI.Interfaces;
using NotesAPI.Models;

namespace NotesAPI.Services
{
    public class NoteService : INoteService
    {
        private static List<Note> _notes = new List<Note>();

        public Note CreateNote(CreateNoteDTO dto)
        {
            if (string.IsNullOrEmpty(dto.Title))
                throw new ArgumentException("Title is required");

            var note = new Note
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow
            };

            _notes.Add(note);

            return note;
        }

        public List<Note> GetAllNotes()
        {
            return _notes;
        }

        public Note GetNoteById(Guid id)
        {
            var note = _notes.FirstOrDefault(x => x.Id == id);

            if (note == null)
                throw new Exception("Note not found");

            return note;
        }
    }
}