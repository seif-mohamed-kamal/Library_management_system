
namespace LibraryManagementFSharp

open System

module BookQueries =

    // Adding a new book feature 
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