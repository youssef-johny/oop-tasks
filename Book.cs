namespace LibraryManagement;

public sealed class Book
{
    private Member? borrower;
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
        if (borrower is not null)
            throw new InvalidOperationException("Return this book through its borrower.");
        if (IsAvailable)
            throw new InvalidOperationException("This book is already available.");
        IsAvailable = true;
    }

    internal void BorrowFor(Member member)
    {
        Borrow();
        borrower = member;
    }

    internal void ReturnFor(Member member)
    {
        if (!ReferenceEquals(borrower, member))
            throw new InvalidOperationException("This member did not borrow the book.");
        borrower = null;
        IsAvailable = true;
    }
}
