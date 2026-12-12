namespace LibraryManagementFSharp

open System

// Represent borrowing status of a book
type BookStatus =
    | Available
    | Borrowed of borrowDate: DateTime

// Represents a book in the library
type Book =
    {
        Id: int
        Title: string
        Author: string
        Genre: string
        Status: BookStatus
    }
