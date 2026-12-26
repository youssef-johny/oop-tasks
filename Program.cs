using LibraryManagement;

var library = new Library("City Central Library");
var book1 = new Book("Design Patterns", "Gang of Four", "978-0201633610");
var book2 = new Book("Clean Code", "Robert Martin", "978-0132350884");
var book3 = new Book("The Pragmatic Programmer", "Andy Hunt", "978-0135957059");
library.AddBook(book1);
library.AddBook(book2);
library.AddBook(book3);

var member1 = new Member("Alice Johnson", "M001");
var member2 = new Member("Bob Smith", "M002");
library.RegisterMember(member1);
library.RegisterMember(member2);

library.DisplayAvailableBooks();
library.LendBook(member1, book1.Isbn);
Console.WriteLine($"\n{member1.Name} borrowed: {book1.Title}\n");
library.DisplayAvailableBooks();
library.ReceiveBook(member1, book1.Isbn);
Console.WriteLine($"\n{member1.Name} returned: {book1.Title}");
