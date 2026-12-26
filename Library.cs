namespace LibraryManagement;

public sealed class Library
{
    private readonly List<Book> books = new();
    private readonly List<Member> members = new();
    public string Name { get; }
    public IReadOnlyList<Book> Books { get; }
    public IReadOnlyList<Member> Members { get; }

    public Library(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        Books = books.AsReadOnly();
        Members = members.AsReadOnly();
    }

    public void AddBook(Book book)
    {
        ArgumentNullException.ThrowIfNull(book);
        if (books.Any(existing => existing.Isbn == book.Isbn))
            throw new InvalidOperationException("A book with this ISBN already exists.");
        books.Add(book);
    }

    public void RegisterMember(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);
        if (members.Any(existing => existing.MemberId == member.MemberId))
            throw new InvalidOperationException("A member with this ID already exists.");
        members.Add(member);
    }

    public void LendBook(Member member, string isbn)
    {
        EnsureRegistered(member);
        Book book = FindBook(isbn);
        if (member.BorrowedBooks.Contains(book))
            throw new InvalidOperationException("This member already borrowed the book.");
        book.Borrow();
        member.BorrowBook(book);
    }

    public void ReceiveBook(Member member, string isbn)
    {
        EnsureRegistered(member);
        Book book = FindBook(isbn);
        if (!member.BorrowedBooks.Contains(book) || book.IsAvailable)
            throw new InvalidOperationException("This member did not borrow the book.");
        member.ReturnBook(book);
        book.ReturnBook();
    }

    public void DisplayAvailableBooks()
    {
        Console.WriteLine($"Available books in {Name}:");
        foreach (Book book in books.Where(book => book.IsAvailable))
            Console.WriteLine($"- {book.GetInfo()}");
    }

    private Book FindBook(string isbn)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(isbn);
        return books.FirstOrDefault(book => book.Isbn == isbn.Trim())
            ?? throw new KeyNotFoundException("No book with this ISBN exists in the library.");
    }

    private void EnsureRegistered(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);
        if (!members.Contains(member))
            throw new InvalidOperationException("This member is not registered in the library.");
    }
}
