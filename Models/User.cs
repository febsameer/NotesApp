using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace NotesApp.Models
{
    public class User
    {
        [JsonIgnore]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }
        [JsonIgnore]
        public ICollection<Note> Notes { get; set; } = new List<Note>();
    }
}
