using System;

class Program
{
    static void Main()
    {
        Library library = new Library("City Central Library");

        Book book1 = new Book("Design Patterns", "Gang of Four", "978-0201633610");
        Book book2 = new Book("Clean Code", "Robert Martin", "978-0132350884");
        Book book3 = new Book("The Pragmatic Programmer", "Andy Hunt", "978-0135957059");

        library.AddBook(book1);
        library.AddBook(book2);
        library.AddBook(book3);

        Member member1 = new Member("Alice Johnson", "M001");
        Member member2 = new Member("Bob Smith", "M002");

        library.RegisterMember(member1);
        library.RegisterMember(member2);

        library.DisplayAvailableBooks();
        Console.WriteLine();

        library.LendBook(member1, "978-0201633610");
        Console.WriteLine();

        library.DisplayAvailableBooks();
        Console.WriteLine();

        library.ReceiveBook(member1, "978-0201633610");
    }
}
