using System;
using System.Collections.Generic;

public class Library
{
    public string Name { get; set; }
    public List<Book> Books { get; set; }
    public List<Member> Members { get; set; }

    public Library(string name)
    {
        Name = name;
        Books = new List<Book>();
        Members = new List<Member>();
    }

    public void AddBook(Book book)
    {
        Books.Add(book);
    }

    public void RegisterMember(Member member)
    {
        Members.Add(member);
    }

    public void LendBook(Member member, string isbn)
    {
        Book? book = Books.Find(b => b.Isbn == isbn && b.IsAvailable);
        if (book == null)
        {
            Console.WriteLine($"Book with ISBN {isbn} is not available.");
            return;
        }

        book.Borrow();
        member.BorrowBook(book);
        Console.WriteLine($"{member.Name} borrowed: {book.Title}");
    }

    public void ReceiveBook(Member member, string isbn)
    {
        Book? book = member.BorrowedBooks.Find(b => b.Isbn == isbn);
        if (book == null)
        {
            Console.WriteLine($"{member.Name} does not have a book with ISBN {isbn}.");
            return;
        }

        book.ReturnBook();
        member.ReturnBook(book);
        Console.WriteLine($"{member.Name} returned: {book.Title}");
    }

    public void DisplayAvailableBooks()
    {
        Console.WriteLine($"Available books in {Name}:");
        foreach (Book book in Books)
        {
            if (book.IsAvailable)
            {
                Console.WriteLine(book.GetInfo());
            }
        }
    }
}
