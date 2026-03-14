using NotesAPI.DTO;
using NotesAPI.Models;

namespace NotesAPI.Interfaces
{
    public interface INoteService
    {
        Note CreateNote(CreateNoteDTO dto);

        List<Note> GetAllNotes();

        Note GetNoteById(Guid id);
    }
}