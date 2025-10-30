using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using NotesApp.DTO;
using NotesApp.Models;

namespace NotesApp.Services
{
    public class NotesService : INotesService
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;
        private readonly IUsersService _users;

        public NotesService(AppDbContext db, IMapper mapper, IUsersService users)
        {
            _db = db; _mapper = mapper; _users = users;
        }

        public async Task<IEnumerable<NoteReadDto>> GetAllAsync() =>
            await _db.Notes
                .OrderByDescending(n => n.CreatedAt)
                .Include(n => n.User)
                .ProjectTo<NoteReadDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

        public async Task<IEnumerable<NoteReadDto>> GetByUserAsync(int userId) =>
            await _db.Notes
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Include(n => n.User)
                .ProjectTo<NoteReadDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

        public async Task<NoteReadDto?> GetAsync(int id) =>
            await _db.Notes
                .Where(n => n.Id == id)
                .Include(n => n.User)
                .ProjectTo<NoteReadDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();

        public async Task<NoteReadDto> CreateAsync(NoteCreateDto dto)
        {
            if (!await _users.ExistsAsync(dto.UserId))
                throw new ArgumentException("Invalid UserId.");

            var entity = _mapper.Map<Note>(dto);
            _db.Notes.Add(entity);
            await _db.SaveChangesAsync();

            var saved = await _db.Notes.Include(n => n.User).FirstAsync(n => n.Id == entity.Id);
            return _mapper.Map<NoteReadDto>(saved);
        }

        public async Task<bool> UpdateAsync(int id, NoteUpdateDto dto)
        {
            var n = await _db.Notes.FindAsync(id);
            if (n is null) return false;

            _mapper.Map(dto, n);
            n.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var n = await _db.Notes.FindAsync(id);
            if (n is null) return false;
            _db.Notes.Remove(n);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
