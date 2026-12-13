# Library Management System

A simple desktop-based Library Management System developed using **F# and Windows Forms (.NET 8)**. The application allows users to manage library books, search for books, borrow and return books, and monitor book availability through a graphical user interface.

## Project Overview

The Library Management System provides an easy way to organize and manage a collection of books.

Users can add new books, search for books by title, borrow available books, return borrowed books, and view the current status of all books.

The project demonstrates functional programming concepts in F# and integrates them with a Windows Forms graphical user interface.

## Features

### 1. Add a New Book
- Add a book using its ID, title, author, and genre.
- Validate all required fields.
- Prevent duplicate book IDs.
- New books are automatically marked as Available.

### 2. Search for a Book
- Search for books using their titles.
- Support partial title matching.
- Search is case-insensitive.

### 3. Borrow a Book
- Borrow a book using its unique ID.
- Automatically record the borrowing date and time.
- Prevent borrowing a book that is already borrowed.
- Display an error if the book does not exist.

### 4. Return a Book
- Return a previously borrowed book using its ID.
- Update its status to Available.
- Prevent returning a book that is already available.

### 5. Display Books
- Display all books in the library.
- Display available books only.
- Display borrowed books only.
- Show each book's ID, title, author, genre, status, and borrowing date.

### 6. Dashboard Statistics
- Total number of books.
- Number of available books.
- Number of borrowed books.

## Technologies Used

- **Programming Language:** F#
- **Framework:** .NET 8
- **User Interface:** Windows Forms
- **Data Organization:** Immutable F# Map
- **Version Control:** Git and GitHub
- **IDE:** Visual Studio / Visual Studio Code

## Project Structure

```text
LibraryManagementSystem/
│
├── Models/
│   └── Book.fs
│
├── Services/
│   ├── BookQueries.fs
│   └── Borrowing.fs
│
├── UI/
│   └── MainForm.fs
│
├── Program.fs
│
├── LibraryManagementFSharp.fsproj
│
├── README.md
│
└── .gitignore
```

## Project Architecture

The project is organized into three main layers:

### Models
Contains the data structures used by the application.

**Book.fs**
- Defines the Book record.
- Defines the BookStatus discriminated union.
- Stores book information and borrowing status.

### Services
Contains the business logic of the application.

**BookQueries.fs**
- addBook
- searchByTitle
- getAllBooks
- getAvailableBooks
- getBorrowedBooks

**Borrowing.fs**
- borrowBook
- returnBook

### UI
Contains the Windows Forms graphical interface.

**MainForm.fs**
- Creates the application window.
- Provides input fields and buttons.
- Displays books in a DataGridView.
- Connects user actions to the service functions.
- Displays success and validation messages.

**Program.fs**
- Contains the application's entry point.
- Initializes Windows Forms.
- Starts the MainForm.

## Functional Programming Concepts

This project demonstrates several functional programming concepts:

### 1. Immutable Data
Books are stored in an immutable `Map<int, Book>`.

Instead of modifying the original Map, operations return a new updated Map.

### 2. Records
The Book record groups related information:

```fsharp
type Book =
    {
        Id: int
        Title: string
        Author: string
        Genre: string
        Status: BookStatus
    }
```

### 3. Discriminated Unions
The BookStatus type represents the possible states of a book:

```fsharp
type BookStatus =
    | Available
    | Borrowed of borrowDate: DateTime
```

### 4. Pattern Matching
Pattern matching is used to handle different book statuses and operation results.

### 5. First-Class Functions
Functions are used as reusable values and passed as event handlers in the Windows Forms interface.

### 6. Result Type
The `Result` type handles successful operations and errors:

```fsharp
Result<Map<int, Book>, string>
```

It allows the application to return either:
- `Ok`: The operation succeeded.
- `Error`: The operation failed with an error message.

## Installation and Execution

### Requirements
- Windows operating system.
- .NET 8 SDK or compatible SDK.
- Visual Studio or Visual Studio Code.

### Steps

1. Clone the repository:

```bash
git clone https://github.com/YOUR-USERNAME/LibraryManagementSystem.git
```

2. Navigate to the project directory:

```bash
cd LibraryManagementSystem
```

3. Restore dependencies:

```bash
dotnet restore
```

4. Build the project:

```bash
dotnet build
```

5. Run the application:

```bash
dotnet run
```

## Application Usage

1. Enter the book ID, title, author, and genre.
2. Click **Add Book** to add a new book.
3. Enter a title in the search field and click **Search**.
4. Enter a book ID and click **Borrow** to borrow a book.
5. Enter a book ID and click **Return** to return a book.
6. Use the All Books, Available, and Borrowed buttons to filter the collection.
7. Use Refresh to display the complete collection again.

## Data Handling

The current implementation stores books in an in-memory immutable Map.

This means book information is maintained while the application is running but is not permanently saved after closing the application.

## Team Collaboration

The project is developed collaboratively using Git and GitHub.

Each team member works on a separate branch, commits their changes, and submits a Pull Request to merge their work into the main branch.

## Project Goals

- Apply functional programming concepts using F#.
- Develop a desktop application using Windows Forms.
- Practice immutable data structures and pattern matching.
- Implement reliable book borrowing and returning operations.
- Gain practical experience with Git and GitHub collaboration.

---

**Project:** Library Management System  
**Language:** F#  
**Framework:** .NET 8 Windows Forms
