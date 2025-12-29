
Library book = new Library();

book.AddBook(new Book("The Great Gatsby", "Scott Fitzgerald", 1925));
book.AddBook(new Book("To Kill a Mockingbird", "Harper Lee", 1960));
book.SearchBook("great");
book.SearchBook("1984");
book.RemoveBook(new Book("The Bobbsey Twins", "Laura Lee Hope", 1921));
book.SearchBook("great");

