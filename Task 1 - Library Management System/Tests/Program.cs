using LibraryManagement;

static void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

static void Expect<T>(Action action) where T : Exception
{
    try { action(); }
    catch (T) { return; }
    throw new Exception($"Expected {typeof(T).Name}.");
}

Expect<ArgumentException>(() => new Book(" ", "Author", "123"));
Expect<ArgumentException>(() => new Book("Title", " ", "123"));
Expect<ArgumentException>(() => new Book("Title", "Author", " "));
Expect<ArgumentException>(() => new Member("Name", " "));
Expect<ArgumentException>(() => new Library(" "));

var standaloneBook = new Book(" Title ", " Author ", " 456 ");
Check(standaloneBook.Isbn == "456" && standaloneBook.Title == "Title", "Book fields are trimmed");
standaloneBook.Borrow();
Expect<InvalidOperationException>(standaloneBook.Borrow);
standaloneBook.ReturnBook();
Expect<InvalidOperationException>(standaloneBook.ReturnBook);
var standaloneMember = new Member("Name", "M0");
standaloneMember.BorrowBook(standaloneBook);
Check(!standaloneBook.IsAvailable && standaloneMember.BorrowedBooks.Contains(standaloneBook), "Member borrowing synchronizes state");
Expect<InvalidOperationException>(standaloneBook.ReturnBook);
Expect<InvalidOperationException>(() => standaloneMember.BorrowBook(standaloneBook));
standaloneMember.ReturnBook(standaloneBook);
Check(standaloneBook.IsAvailable && standaloneMember.BorrowedBooks.Count == 0, "Member return synchronizes state");
Expect<InvalidOperationException>(() => standaloneMember.ReturnBook(standaloneBook));

var library = new Library("Test Library");
var book = new Book("A Book", "An Author", "123");
var alice = new Member("Alice", "M1");
var bob = new Member("Bob", "M2");
library.AddBook(book);
library.RegisterMember(alice);
library.RegisterMember(bob);
Check(book.IsAvailable && alice.BorrowedBooks.Count == 0, "Initial state");
Check(book.GetInfo().Contains("123") && alice.GetInfo().Contains("M1"), "Information");
Expect<InvalidOperationException>(() => library.AddBook(new Book("Other", "Author", "123")));
Expect<InvalidOperationException>(() => library.RegisterMember(new Member("Other", "M1")));
Expect<InvalidOperationException>(() => library.LendBook(new Member("Guest", "M3"), "123"));
Expect<KeyNotFoundException>(() => library.LendBook(alice, "missing"));
Expect<ArgumentException>(() => library.LendBook(alice, " "));
Expect<InvalidOperationException>(() => library.ReceiveBook(new Member("Alice", "M1"), "123"));
library.LendBook(alice, "123");
Check(!book.IsAvailable && alice.BorrowedBooks.Contains(book), "Lending updates both objects");
Expect<InvalidOperationException>(book.ReturnBook);
Expect<InvalidOperationException>(() => bob.BorrowBook(book));
Expect<InvalidOperationException>(() => bob.ReturnBook(book));
Check(!book.IsAvailable && alice.BorrowedBooks.Contains(book) && bob.BorrowedBooks.Count == 0,
    "Direct invalid operations preserve the loan");
Expect<InvalidOperationException>(() => library.LendBook(bob, "123"));
Expect<InvalidOperationException>(() => library.LendBook(alice, "123"));
Expect<InvalidOperationException>(() => library.ReceiveBook(bob, "123"));
Check(!book.IsAvailable && alice.BorrowedBooks.Contains(book), "Invalid return preserves state");
using var output = new StringWriter();
TextWriter original = Console.Out;
try
{
    Console.SetOut(output);
    library.DisplayAvailableBooks();
    Check(!output.ToString().Contains("A Book"), "Borrowed books are hidden");
    library.ReceiveBook(alice, "123");
    library.DisplayAvailableBooks();
}
finally { Console.SetOut(original); }
Check(book.IsAvailable && alice.BorrowedBooks.Count == 0, "Return updates both objects");
Check(output.ToString().Contains("A Book"), "Returned books are displayed");
Expect<InvalidOperationException>(() => library.ReceiveBook(alice, "123"));
library.LendBook(bob, " 123 ");
Check(!book.IsAvailable && bob.BorrowedBooks.Contains(book) && alice.BorrowedBooks.Count == 0,
    "Returned book can be lent to another member");
library.ReceiveBook(bob, "123");
Check(book.IsAvailable && bob.BorrowedBooks.Count == 0, "Second loan returns cleanly");
Console.WriteLine("All library checks passed.");
