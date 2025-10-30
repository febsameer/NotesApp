using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using NotesApp.DTO;
using NotesApp.Models;

namespace NotesApp.Services
{
    public class UsersService : IUsersService
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;

        public UsersService(AppDbContext db, IMapper mapper)
        {
            _db = db; _mapper = mapper;
        }

        public async Task<IEnumerable<UserReadDto>> GetAllAsync()
        {
            return await _db.Users
            .Include(u => u.Notes)
            .ProjectTo<UserReadDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
        }

        public async Task<UserReadDto?> GetAsync(int id)
        {
            return await _db.Users
            .Where(u => u.Id == id)
            .Include(u => u.Notes)
            .ProjectTo<UserReadDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
        }

        public async Task<UserReadDto> CreateAsync(UserCreateDto dto)
        {
            var u = _mapper.Map<User>(dto);
            _db.Users.Add(u);
            await _db.SaveChangesAsync();

            return _mapper.Map<UserReadDto>(await _db.Users.Include(x => x.Notes).FirstAsync(x => x.Id == u.Id));
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _db.Users.AnyAsync(u => u.Id == id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            User? user = await _db.Users.FindAsync(id);
            if (user == null)
            {
                return false;
            }

            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}