namespace Api.Database.Entities;

public class Book
{
    public Guid BookId { get; set; } = Guid.CreateVersion7();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int RelaseDate { get; set; }

    public ICollection<Author> Authors { get; set; } = new List<Author>();
}
