namespace LibraryManagement;

public sealed class Member
{
    private readonly List<Book> borrowedBooks = new();
    public string Name { get; }
    public string MemberId { get; }
    public IReadOnlyList<Book> BorrowedBooks { get; }

    public Member(string name, string memberId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(memberId);
        Name = name.Trim();
        MemberId = memberId.Trim();
        BorrowedBooks = borrowedBooks.AsReadOnly();
    }

    public string GetInfo() => $"{Name} (ID: {MemberId}), borrowed books: {borrowedBooks.Count}";

    public void BorrowBook(Book book)
    {
        ArgumentNullException.ThrowIfNull(book);
        if (borrowedBooks.Contains(book))
            throw new InvalidOperationException("This member already borrowed the book.");
        book.BorrowFor(this);
        borrowedBooks.Add(book);
    }

    public void ReturnBook(Book book)
    {
        ArgumentNullException.ThrowIfNull(book);
        if (!borrowedBooks.Contains(book))
            throw new InvalidOperationException("This member did not borrow the book.");
        book.ReturnFor(this);
        borrowedBooks.Remove(book);
    }
}
