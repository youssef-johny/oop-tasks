namespace LibraryManagement;

public sealed class Book
{
    public string Title { get; }
    public string Author { get; }
    public string Isbn { get; }
    public bool IsAvailable { get; private set; } = true;

    public Book(string title, string author, string isbn)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(author);
        ArgumentException.ThrowIfNullOrWhiteSpace(isbn);
        Title = title.Trim();
        Author = author.Trim();
        Isbn = isbn.Trim();
    }

    public string GetInfo() => $"{Title} by {Author} (ISBN: {Isbn})";

    public void Borrow()
    {
        if (!IsAvailable)
            throw new InvalidOperationException("This book is already borrowed.");
        IsAvailable = false;
    }

    public void ReturnBook()
    {
        if (IsAvailable)
            throw new InvalidOperationException("This book is already available.");
        IsAvailable = true;
    }
}
