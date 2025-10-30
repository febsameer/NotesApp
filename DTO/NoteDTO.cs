using NotesApp.Models;
using System.ComponentModel.DataAnnotations;

namespace NotesApp.DTO
{
    public record NoteCreateDto(
        [Required] string Title,
        [Required] string Content,
        int Priority,
        int UserId
    );

    public record NoteUpdateDto(
        [Required] string Title,
        [Required] string Content,
        Priority Priority
    );

    public record NoteReadDto(
        int Id,
        string Title,
        string Content,
        Priority Priority,
        DateTime CreatedAt,
        DateTime? UpdatedAt,
        int UserId,
        string? UserName
    );
}