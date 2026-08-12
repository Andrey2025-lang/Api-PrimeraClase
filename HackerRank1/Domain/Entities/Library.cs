using System.Text.Json.Serialization;

namespace LibraryService.WebAPI.Domain.Entities;

public class Library
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    [JsonIgnore]
    public ICollection<Book> Books { get; set; } = new List<Book>();
}