using NotesApp.DTO;
using NotesApp.Models;

namespace NotesApp.Services
{
    public interface INotesService
    {
        Task<IEnumerable<NoteReadDto>> GetAllAsync();
        Task<IEnumerable<NoteReadDto>> GetByUserAsync(int userId);
        Task<NoteReadDto?> GetAsync(int id);
        Task<NoteReadDto> CreateAsync(NoteCreateDto dto);
        Task<bool> UpdateAsync(int id, NoteUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
