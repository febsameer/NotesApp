using AutoMapper;
using NotesApp.DTO;
using NotesApp.Models;

namespace NotesApp
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserReadDto>()
                .ForMember(d => d.NotesCount, opt => opt.MapFrom(s => s.Notes.Count));
            CreateMap<UserCreateDto, User>();

            CreateMap<Note, NoteReadDto>()
                .ForMember(d => d.UserName, opt => opt.MapFrom(s => s.User != null ? s.User.Name : null));
            CreateMap<NoteCreateDto, Note>();
            CreateMap<NoteUpdateDto, Note>();
        }
    }
}
