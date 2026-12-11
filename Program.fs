module Program

open System
open System.Windows.Forms

[<EntryPoint; STAThread>]
let main _ =
    Application.SetHighDpiMode(HighDpiMode.SystemAware) |> ignore
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)
    Application.Run(MainForm.build ())
    0