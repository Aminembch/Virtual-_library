using System;
using System.Collections.Generic;

class Book
{
    public string Title;
    public string Author;
    public bool IsBorrowed;

    public Book(string title, string author)
    {
        Title = title;
        Author = author;
        IsBorrowed = false;
    }
}

class Member
{
    public string Name;

    public Member(string name)
    {
        Name = name;
    }
}

class Loan
{
    public Member Member;
    public List<Book> BorrowedBooks;

    public Loan(Member member)
    {
        Member = member;
        BorrowedBooks = new List<Book>();
    }

    public void BorrowBook(Book book)
    {
        if (book.IsBorrowed)
        {
            Console.WriteLine("This book is already borrowed.");
        }
        else
        {
            book.IsBorrowed = true;
            BorrowedBooks.Add(book);
            Console.WriteLine("You borrowed: " + book.Title);
        }
    }

    public void ReturnBook(Book book)
    {
        if (BorrowedBooks.Contains(book))
        {
            book.IsBorrowed = false;
            BorrowedBooks.Remove(book);
            Console.WriteLine("You returned: " + book.Title);
        }
        else
        {
            Console.WriteLine("You have not borrowed this book.");
        }
    }
}

class Program
{
    static void Main()
    {
        List<Book> books = new List<Book>
        {
            new Book("Elements", "Euclid"),
            new Book("Disquisitiones Arithmeticae", "Carl Friedrich Gauss"),
            new Book("An Introduction to the Theory of Numbers", "G. H. Hardy and E. M. Wright"),
            new Book("Calculus", "Michael Spivak"),
            new Book("What Is Mathematics?", "Richard Courant and Herbert Robbins")
        };

        Console.Write("Enter your name: ");
        string name = Console.ReadLine() ?? "";

        Member member = new Member(name);
        Loan loan = new Loan(member);

        while (true)
        {
            Console.WriteLine("\n1. Show all books");
            Console.WriteLine("2. Borrow a book");
            Console.WriteLine("3. Return a book");
            Console.WriteLine("4. Show my borrowed books");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                for (int i = 0; i < books.Count; i++)
                {
                    string status = books[i].IsBorrowed ? "Borrowed" : "Available";
                    Console.WriteLine((i + 1) + ". " + books[i].Title
                        + " - " + books[i].Author + " - " + status);
                }
            }
            else if (choice == "2")
            {
                for (int i = 0; i < books.Count; i++)
                {
                    Console.WriteLine((i + 1) + ". " + books[i].Title);
                }

                Console.Write("Enter the book number to borrow: ");
                int number = Convert.ToInt32(Console.ReadLine());

                if (number >= 1 && number <= books.Count)
                {
                    loan.BorrowBook(books[number - 1]);
                }
                else
                {
                    Console.WriteLine("That book number does not exist.");
                }
            }
            else if (choice == "3")
            {
                for (int i = 0; i < books.Count; i++)
                {
                    Console.WriteLine((i + 1) + ". " + books[i].Title);
                }

                Console.Write("Enter the book number to return: ");
                int number = Convert.ToInt32(Console.ReadLine());

                if (number >= 1 && number <= books.Count)
                {
                    loan.ReturnBook(books[number - 1]);
                }
                else
                {
                    Console.WriteLine("That book number does not exist.");
                }
            }
            else if (choice == "4")
            {
                if (loan.BorrowedBooks.Count == 0)
                {
                    Console.WriteLine("You have not borrowed any books.");
                }
                else
                {
                    Console.WriteLine("Books borrowed by " + member.Name + ":");

                    foreach (Book book in loan.BorrowedBooks)
                    {
                        Console.WriteLine("- " + book.Title);
                    }
                }
            }
            else if (choice == "0")
            {
                Console.WriteLine("Goodbye!");
                break;
            }
            else
            {
                Console.WriteLine("Please choose a valid option.");
            }
        }
    }
}