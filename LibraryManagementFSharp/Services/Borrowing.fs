namespace LibraryManagementFSharp

open System

/// Operations that change a book's borrowing status.
module Borrowing =

    /// Borrows a book and records the current date and time.
    let borrowBook (id: int) (books: Map<int, Book>)
                   : Result<Map<int, Book>, string> =
        match books.TryFind id with
        | None -> Error "Book not found."
        | Some book ->
            match book.Status with
            | Borrowed _ -> Error "This book is already borrowed."
            | Available ->
                let updatedBook =
                    { book with Status = Borrowed DateTime.Now }
                Ok (books.Add(id, updatedBook))

    /// Returns a borrowed book and changes its status to Available.
    let returnBook (id: int) (books: Map<int, Book>)
                   : Result<Map<int, Book>, string> =
        match books.TryFind id with
        | None -> Error "Book not found."
        | Some book ->
            match book.Status with
            | Available -> Error "This book is already available."
            | Borrowed _ ->
                let updatedBook = { book with Status = Available }
                Ok (books.Add(id, updatedBook))
