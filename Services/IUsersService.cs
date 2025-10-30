using NotesApp.DTO;
using NotesApp.Models;

namespace NotesApp.Services
{
    public interface IUsersService
    {
        Task<IEnumerable<UserReadDto>> GetAllAsync();
        Task<UserReadDto?> GetAsync(int id);
        Task<UserReadDto> CreateAsync(UserCreateDto dto);
        Task<bool> ExistsAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}
