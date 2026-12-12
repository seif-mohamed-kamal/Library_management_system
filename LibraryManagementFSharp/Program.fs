namespace LibraryManagementFSharp

open System
open System.Drawing
open System.Windows.Forms

module Program =

    [<EntryPoint; STAThread>]
    let main _ =

        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(false)

        let form = new Form()
        form.Text <- "Library Management System"
        form.Width <- 900
        form.Height <- 600
        form.StartPosition <- FormStartPosition.CenterScreen

        let label = new Label()
        label.Text <- "Welcome to Library Management System"
        label.AutoSize <- true
        label.Location <- Point(230, 200)
        label.Font <- new Font("Arial", 18.0f)

        form.Controls.Add(label)

        Application.Run(form)

        0
