class Book:
    def __init__(self, title: str, author: str) -> None:
        self.title = title
        self.author = author
        self.is_borrowed: bool = False


class Member:
    def __init__(self, name: str) -> None:
        self.name = name


class Loan:
    def __init__(self, member: Member) -> None:
        self.member = member
        self.borrowed_books: list[Book] = []

    def borrow_book(self, book: Book) -> None:
        if book.is_borrowed:
            print("This book is already borrowed.")
        else:
            book.is_borrowed = True
            self.borrowed_books.append(book)
            print("You borrowed:", book.title)

    def return_book(self, book: Book) -> None:
        if book in self.borrowed_books:
            book.is_borrowed = False
            self.borrowed_books.remove(book)
            print("You returned:", book.title)
        else:
            print("You have not borrowed this book.")


books = [
    Book("Elements", "Euclid"),
    Book("Disquisitiones Arithmeticae", "Carl Friedrich Gauss"),
    Book("An Introduction to the Theory of Numbers", "G. H. Hardy and E. M. Wright"),
    Book("Calculus", "Michael Spivak"),
    Book("What Is Mathematics?", "Richard Courant and Herbert Robbins")
]

name = input("Enter your name: ")
member = Member(name)
loan = Loan(member)

while True:
    print("\n1. Show all books")
    print("2. Borrow a book")
    print("3. Return a book")
    print("4. Show my borrowed books")
    print("0. Exit")

    choice = input("Choose an option: ")

    if choice == "1":
        for i in range(len(books)):
            status = "Borrowed" if books[i].is_borrowed else "Available"
            print(i + 1, books[i].title, "-", books[i].author, "-", status)

    elif choice == "2":
        for i in range(len(books)):
            print(i + 1, books[i].title)

        number = int(input("Enter the book number to borrow: "))

        if 1 <= number <= len(books):
            loan.borrow_book(books[number - 1])
        else:
            print("That book number does not exist.")

    elif choice == "3":
        for i in range(len(books)):
            print(i + 1, books[i].title)

        number = int(input("Enter the book number to return: "))

        if 1 <= number <= len(books):
            loan.return_book(books[number - 1])
        else:
            print("That book number does not exist.")

    elif choice == "4":
        if len(loan.borrowed_books) == 0:
            print("You have not borrowed any books.")
        else:
            print("Books borrowed by", member.name + ":")
            for book in loan.borrowed_books:
                print("-", book.title)

    elif choice == "0":
        print("Goodbye!")
        break

    else:
        print("Please choose a valid option.")