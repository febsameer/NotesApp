using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NotesApp.DTO;
using NotesApp.Models;
using NotesApp.Services;

namespace NotesApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController : ControllerBase
    {
        private readonly INotesService _svc;
        private readonly IMapper _mapper;

        public NotesController(INotesService svc, IMapper mapper)
        {
            _svc = svc;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var notes = await _svc.GetAllAsync();
            var result = _mapper.Map<List<NoteReadDto>>(notes);
            return Ok(result);
        }

        [HttpGet("by-user/{userId:int}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var notes = await _svc.GetByUserAsync(userId);
            var result = _mapper.Map<List<NoteReadDto>>(notes);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var note = await _svc.GetAsync(id);
            if (note == null)
            {
                return NotFound();
            }

            var dto = _mapper.Map<NoteReadDto>(note);
            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Create(NoteCreateDto dto)
        {
            if (!ModelState.IsValid) 
                return ValidationProblem(ModelState);
            var created = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, NoteUpdateDto dto)
        {
            if (!ModelState.IsValid) 
                return ValidationProblem(ModelState);
            return await _svc.UpdateAsync(id, dto) ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _svc.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}