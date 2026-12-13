namespace LibraryManagementFSharp

open System

/// Operations for adding, searching, and listing books.
module BookQueries =

    /// Adds a book to the immutable library Map after validating its details.
    let addBook (id: int) (title: string) (author: string)
                (genre: string) (books: Map<int, Book>)
                : Result<Map<int, Book>, string> =
        if id <= 0 then
            Error "Book ID must be a positive number."
        elif books.ContainsKey id then
            Error "A book with this ID already exists."
        elif String.IsNullOrWhiteSpace title then
            Error "Please enter the book title."
        elif String.IsNullOrWhiteSpace author then
            Error "Please enter the author's name."
        elif String.IsNullOrWhiteSpace genre then
            Error "Please enter the book genre."
        else
            let newBook =
                {
                    Id = id
                    Title = title.Trim()
                    Author = author.Trim()
                    Genre = genre.Trim()
                    Status = Available
                }

            Ok (books.Add(id, newBook))

    /// Searches for books whose titles contain the supplied text, ignoring case.
    let searchByTitle (searchText: string) (books: Map<int, Book>) : Book list =
        if String.IsNullOrWhiteSpace searchText then
            []
        else
            books
            |> Map.toList
            |> List.map snd
            |> List.filter (fun book ->
                book.Title.Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase))

    /// Returns every book in the library.
    let getAllBooks (books: Map<int, Book>) : Book list =
        books |> Map.toList |> List.map snd

    /// Returns only books that are currently available.
    let getAvailableBooks (books: Map<int, Book>) : Book list =
        getAllBooks books
        |> List.filter (fun book -> book.Status = Available)

    /// Returns only books that are currently borrowed.
    let getBorrowedBooks (books: Map<int, Book>) : Book list =
        getAllBooks books
        |> List.filter (fun book ->
            match book.Status with
            | Borrowed _ -> true
            | Available -> false)