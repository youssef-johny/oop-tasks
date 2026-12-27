static void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

static string CaptureOutput(Action action)
{
    TextWriter original = Console.Out;
    using var output = new StringWriter();
    try
    {
        Console.SetOut(output);
        action();
        return output.ToString();
    }
    finally { Console.SetOut(original); }
}

var book = new Book("Design Patterns", "Gang of Four", "123");
var otherBook = new Book("Clean Code", "Robert Martin", "456");
var alice = new Member("Alice", "M001");
var bob = new Member("Bob", "M002");
var library = new Library("City Central Library");

Check(book.Title == "Design Patterns" && book.Author == "Gang of Four" && book.Isbn == "123", "Book details");
Check(book.IsAvailable, "New book is available");
Check(book.GetInfo() == "- Design Patterns by Gang of Four (ISBN: 123)", "Book information");
book.Borrow();
Check(!book.IsAvailable, "Borrow marks book unavailable");
book.ReturnBook();
Check(book.IsAvailable, "Return marks book available");

Check(alice.GetInfo() == "Member: Alice (ID: M001), Borrowed: 0", "Member information");
library.AddBook(book);
library.AddBook(otherBook);
library.RegisterMember(alice);
library.RegisterMember(bob);
Check(library.Books.Count == 2 && library.Members.Count == 2, "Registration");

string available = CaptureOutput(library.DisplayAvailableBooks);
Check(available.Contains("Available books in City Central Library:") && available.Contains("Design Patterns")
    && available.Contains("Clean Code"), "Available books are displayed");

string lent = CaptureOutput(() => library.LendBook(alice, "123"));
Check(lent.Contains("Alice borrowed: Design Patterns"), "Lending message");
Check(!book.IsAvailable && alice.BorrowedBooks.Contains(book), "Lending updates book and member");
Check(alice.GetInfo() == "Member: Alice (ID: M001), Borrowed: 1", "Borrowed count");
available = CaptureOutput(library.DisplayAvailableBooks);
Check(!available.Contains("Design Patterns") && available.Contains("Clean Code"), "Borrowed books are hidden");

string unavailable = CaptureOutput(() => library.LendBook(bob, "123"));
Check(unavailable.Contains("Book with ISBN 123 is not available."), "Unavailable book message");
Check(!book.IsAvailable && bob.BorrowedBooks.Count == 0 && alice.BorrowedBooks.Count == 1,
    "Failed lending leaves records unchanged");
string missing = CaptureOutput(() => library.LendBook(bob, "missing"));
Check(missing.Contains("Book with ISBN missing is not available."), "Unknown ISBN message");
string wrongMember = CaptureOutput(() => library.ReceiveBook(bob, "123"));
Check(wrongMember.Contains("Bob does not have a book with ISBN 123."), "Wrong member return message");
Check(!book.IsAvailable && alice.BorrowedBooks.Contains(book), "Failed return leaves records unchanged");

string returned = CaptureOutput(() => library.ReceiveBook(alice, "123"));
Check(returned.Contains("Alice returned: Design Patterns"), "Return message");
Check(book.IsAvailable && alice.BorrowedBooks.Count == 0, "Return updates book and member");
Check(CaptureOutput(() => library.ReceiveBook(alice, "123")).Contains("does not have a book"),
    "Repeated return message");
CaptureOutput(() => library.LendBook(bob, "123"));
Check(!book.IsAvailable && bob.BorrowedBooks.Contains(book), "Book can be lent again");
CaptureOutput(() => library.ReceiveBook(bob, "123"));
Check(book.IsAvailable && bob.BorrowedBooks.Count == 0, "Second return");

Console.WriteLine("All library checks passed.");
