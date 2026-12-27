using System.Collections.Generic;

public class Member
{
    public string Name { get; set; }
    public string MemberId { get; set; }
    public List<Book> BorrowedBooks { get; set; }

    public Member(string name, string memberId)
    {
        Name = name;
        MemberId = memberId;
        BorrowedBooks = new List<Book>();
    }

    public string GetInfo()
    {
        return $"Member: {Name} (ID: {MemberId}), Borrowed: {BorrowedBooks.Count}";
    }

    public void BorrowBook(Book book)
    {
        BorrowedBooks.Add(book);
    }

    public void ReturnBook(Book book)
    {
        BorrowedBooks.Remove(book);
    }
}
