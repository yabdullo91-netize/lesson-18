

// Library library = new Library();
// library.AddBook(
// new Book("Clean Code", "Robert Martin", 2008, "Programming"));
// library.AddBook(
// new Book("The Hobbit", "Tolkien", 1937, "Fantasy"));
// library.AddBook(
// new Book("C# in Depth", "Jon Skeet", 2019, "Programming"));
// // library.RemoveBook("The Hobbit");
// library.PrintAllBooks();

// System.Console.WriteLine("-------------------");
// var result = library.SearchBookByGenre("Fantasy");
//  int a=library.GetBookCount();
//  System.Console.WriteLine(a);
// foreach (var book in  result)
// {
//     Console.WriteLine(book);
// }



//task2--------------------
using lesson_18;

// Debt mortgage = new Debt(100000, 0.01);
// mortgage.PrintBalance(); 

// mortgage.WaitOneYear();
// mortgage.PrintBalance();



//home task---------------------

// Account account = new Account(100.0);
// account.Deposit(20.0);
// Console.WriteLine(account.Balance);

//task2-------------
// Account1 heikki = new Account1("Heikki's account", 1000.0);
// Account1 personal = new Account1("Personal account", 0);
// heikki.Withdraw(100.0);
// personal.Deposit(100.0);
// Console.WriteLine(heikki.ToString());
// Console.WriteLine(personal.ToString());

//task3------------------
// Dog d = new Dog("Rex", "Husky", 3);
// Console.WriteLine(d);
// //task4------------------
// var p = new Product("Banana", 1.1, 13);
// p.PrintProduct();
//task5--------------------------
Counter counter = new Counter(5);
counter.PrintValue(); 
counter.Decrement();
counter.PrintValue();  
counter.Reset();
counter.PrintValue();  