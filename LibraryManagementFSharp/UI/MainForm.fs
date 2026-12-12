
namespace LibraryManagementFSharp

open System
open System.Drawing
open System.Windows.Forms

type MainForm() as this =
    inherit Form()

    // =========================================================
    // APPLICATION STATE
    // =========================================================

    let mutable books: Map<int, Book> = Map.empty

    // =========================================================
    // COLORS
    // =========================================================

    let navy = Color.FromArgb(25, 38, 68)
    let blue = Color.FromArgb(59, 110, 230)
    let background = Color.FromArgb(244, 247, 252)
    let white = Color.White
    let textColor = Color.FromArgb(45, 55, 75)
    let muted = Color.FromArgb(120, 130, 150)
    let green = Color.FromArgb(35, 155, 105)
    let orange = Color.FromArgb(230, 145, 45)
    let red = Color.FromArgb(220, 75, 75)

    // =========================================================
    // CONTROLS
    // =========================================================

    let idInput = new TextBox()
    let titleInput = new TextBox()
    let authorInput = new TextBox()
    let genreInput = new TextBox()

    let searchInput = new TextBox()
    let actionIdInput = new TextBox()

    let grid = new DataGridView()

    let totalValue = new Label()
    let availableValue = new Label()
    let borrowedValue = new Label()

    let resultLabel =
        new Label(
            Text = "Showing all books",
            AutoSize = true,
            ForeColor = muted
        )

    // =========================================================
    // UI HELPERS
    // =========================================================

    let makeLabel text size color bold =
        new Label(
            Text = text,
            AutoSize = true,
            Font = new Font(
                "Segoe UI",
                size,
                if bold then FontStyle.Bold else FontStyle.Regular
            ),
            ForeColor = color
        )

    let makeTextBox (input: TextBox) =
        input.Dock <- DockStyle.Fill
        input.Height <- 36
        input.Font <- new Font("Segoe UI", 10.0f)
        input.BorderStyle <- BorderStyle.FixedSingle
        input.BackColor <- white
        input.ForeColor <- textColor
        input.Margin <- Padding(0, 4, 0, 8)

    let makeButton text color =
        let button =
            new Button(
                Text = text,
                Height = 38,
                Width = 140,
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = white,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = Padding(4)
            )

        button.FlatAppearance.BorderSize <- 0
        button

    let makeCard height =
        new Panel(
            BackColor = white,
            Height = height,
            Padding = Padding(16),
            Margin = Padding(0, 0, 0, 12)
        )

    let addField
        (panel: TableLayoutPanel)
        row
        labelText
        (input: TextBox) =

        let label =
            makeLabel labelText 9.5f muted false

        label.Dock <- DockStyle.Fill
        label.TextAlign <- ContentAlignment.MiddleLeft

        makeTextBox input

        panel.Controls.Add(label, 0, row)
        panel.Controls.Add(input, 1, row)

    let showMessage message title icon =
        MessageBox.Show(
            this,
            message,
            title,
            MessageBoxButtons.OK,
            icon
        ) |> ignore

    let parseId (input: TextBox) =
        match Int32.TryParse(input.Text.Trim()) with
        | true, id when id > 0 -> Some id
        | _ -> None

    // =========================================================
    // REFRESH BOOK TABLE AND STATISTICS
    // =========================================================

    let refreshGrid (items: Book list) =

        grid.Rows.Clear()

        for book in items do

            let statusText, borrowDate =
                match book.Status with
                | Available ->
                    "Available", "-"

                | Borrowed date ->
                    "Borrowed",
                    date.ToString("yyyy-MM-dd HH:mm")

            let rowIndex =
                grid.Rows.Add(
                    [|
                        box book.Id
                        box book.Title
                        box book.Author
                        box book.Genre
                        box statusText
                        box borrowDate
                    |]
                )

            let row = grid.Rows.[rowIndex]

            if statusText = "Available" then
                row.Cells.[4].Style.ForeColor <- green
                row.Cells.[4].Style.Font <-
                    new Font("Segoe UI", 9.0f, FontStyle.Bold)
            else
                row.Cells.[4].Style.ForeColor <- orange
                row.Cells.[4].Style.Font <-
                    new Font("Segoe UI", 9.0f, FontStyle.Bold)

        let allBooks = BookQueries.getAllBooks books
        let availableBooks = BookQueries.getAvailableBooks books
        let borrowedBooks = BookQueries.getBorrowedBooks books

        totalValue.Text <- string allBooks.Length
        availableValue.Text <- string availableBooks.Length
        borrowedValue.Text <- string borrowedBooks.Length

        resultLabel.Text <-
            sprintf "Showing %d book(s)" items.Length

    // =========================================================
    // FORM SETTINGS
    // =========================================================

    do
        this.Text <- "Library Management System"
        this.StartPosition <- FormStartPosition.CenterScreen
        this.Size <- Size(1250, 820)
        this.MinimumSize <- Size(1050, 700)
        this.BackColor <- background
        this.Font <- new Font("Segoe UI", 10.0f)

        // =====================================================
        // MAIN ROOT LAYOUT
        // =====================================================

        let root =
            new TableLayoutPanel(
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = background,
                Padding = Padding(0)
            )

        root.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 100.0f)
        ) |> ignore

        root.RowStyles.Add(
            new RowStyle(SizeType.Percent, 100.0f)
        ) |> ignore

        // =====================================================
        // HEADER
        // =====================================================

        let header =
            new Panel(
                Dock = DockStyle.Fill,
                BackColor = navy,
                Padding = Padding(28, 18, 20, 18)
            )

        let headerTitle =
            makeLabel "LIBRARY MANAGEMENT SYSTEM" 19.0f white true

        headerTitle.Location <- Point(28, 18)

        let headerSubtitle =
            makeLabel
                "Manage books, borrowing, and returns in one place."
                9.5f
                (Color.FromArgb(195, 205, 225))
                false

        headerSubtitle.Location <- Point(30, 55)

        header.Controls.Add(headerTitle)
        header.Controls.Add(headerSubtitle)

        root.Controls.Add(header, 0, 0)

        // =====================================================
        // CONTENT AREA
        // =====================================================

        let content =
            new TableLayoutPanel(
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = background,
                Padding = Padding(20)
            )

        content.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 350.0f)
        ) |> ignore

        content.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100.0f)
        ) |> ignore

        root.Controls.Add(content, 0, 1)

        this.Controls.Add(root)

        // =====================================================
        // LEFT PANEL - OPERATIONS
        // =====================================================

        let leftPanel =
            new FlowLayoutPanel(
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = background,
                Padding = Padding(0),
                Margin = Padding(0, 0, 16, 0)
            )

        let operationsTitle =
            makeLabel "BOOK OPERATIONS" 11.0f navy true

        operationsTitle.Margin <- Padding(0, 0, 0, 12)

        leftPanel.Controls.Add(operationsTitle)

        // =====================================================
        // ADD BOOK CARD
        // =====================================================

        let addCard = makeCard 300
        addCard.Width <- 320

        let addTitle =
            makeLabel "Add a New Book" 13.0f textColor true

        addTitle.Dock <- DockStyle.Top
        addTitle.Height <- 30

        let addDescription =
            makeLabel "Enter the book information below." 9.0f muted false

        addDescription.Dock <- DockStyle.Top
        addDescription.Height <- 25

        let addFields =
            new TableLayoutPanel(
                Dock = DockStyle.Top,
                Height = 175,
                ColumnCount = 2,
                RowCount = 4,
                BackColor = white
            )

        addFields.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 65.0f)
        ) |> ignore

        addFields.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100.0f)
        ) |> ignore

        for i in 0 .. 3 do
            addFields.RowStyles.Add(
                new RowStyle(SizeType.Percent, 25.0f)
            ) |> ignore

        addField addFields 0 "ID" idInput
        addField addFields 1 "Title" titleInput
        addField addFields 2 "Author" authorInput
        addField addFields 3 "Genre" genreInput

        let addButton =
            makeButton "Add Book" blue

        addButton.Dock <- DockStyle.Bottom
        addButton.Width <- 280

        addCard.Controls.Add(addFields)
        addCard.Controls.Add(addDescription)
        addCard.Controls.Add(addTitle)
        addCard.Controls.Add(addButton)

        leftPanel.Controls.Add(addCard)

        // =====================================================
        // SEARCH CARD
        // =====================================================

        let searchCard = makeCard 170
        searchCard.Width <- 320

        let searchTitle =
            makeLabel "Search Books" 13.0f textColor true

        searchTitle.Dock <- DockStyle.Top
        searchTitle.Height <- 30

        let searchDescription =
            makeLabel "Search by book title." 9.0f muted false

        searchDescription.Dock <- DockStyle.Top
        searchDescription.Height <- 25

        makeTextBox searchInput

        searchInput.Dock <- DockStyle.Top
        searchInput.Height <- 36
        searchInput.Margin <- Padding(0, 5, 0, 12)

        let searchButton =
            makeButton "Search" blue

        searchButton.Dock <- DockStyle.Bottom
        searchButton.Width <- 280

        searchCard.Controls.Add(searchInput)
        searchCard.Controls.Add(searchDescription)
        searchCard.Controls.Add(searchTitle)
        searchCard.Controls.Add(searchButton)

        leftPanel.Controls.Add(searchCard)
