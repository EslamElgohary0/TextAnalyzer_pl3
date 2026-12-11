module MainForm

open System
open System.Drawing
open System.IO
open System.Windows.Forms
open Theme
open Widgets
open Analyzer

let build () : Form =
    let wa = Screen.PrimaryScreen.WorkingArea
    let form =
        new Form(Text = "Text Analyzer", BackColor = paper,
                 StartPosition = FormStartPosition.CenterScreen,
                 ClientSize = Size(min 1240 (wa.Width - 40), min 780 (wa.Height - 90)),
                 MinimumSize = Size(980, 640))

    let input = InputPanel.create ()
    let stats = StatsPanel.create ()
    let freq = FrequencyPanel.create ()

    let right = makeGrid [ 100.0f ] [ 54.0f; 46.0f ]
    right.Controls.Add(stats.Root, 0, 0)
    right.Controls.Add(freq.Root, 0, 1)
    let body = makeGrid [ 40.0f; 60.0f ] [ 100.0f ]
    body.Padding <- Padding(12)
    body.Controls.Add(input.Root, 0, 0)
    body.Controls.Add(right, 1, 0)
    form.Controls.Add body
    form.Controls.Add (Header.create ())

    let resetAll () =
        stats.Reset()
        freq.Reset()

    let runAnalysis () =
        if String.IsNullOrWhiteSpace input.TextBox.Text then
            MessageBox.Show("Type some text or open a .txt file first.", "Text Analyzer",
                            MessageBoxButtons.OK, MessageBoxIcon.Information) |> ignore
        else
            let a = analyze input.IgnoreCommon.Checked input.TextBox.Text
            stats.Update a
            freq.Update a
            input.Status.Text <- "Done — " + string a.Words + " words analyzed."

    input.AnalyzeBtn.Click.Add(fun _ -> runAnalysis ())

    input.IgnoreCommon.CheckedChanged.Add(fun _ ->
        if not (String.IsNullOrWhiteSpace input.TextBox.Text) then runAnalysis ())

    input.ClearBtn.Click.Add(fun _ ->
        input.TextBox.Clear()
        input.Status.Text <- "Cleared."
        resetAll ())

    input.OpenBtn.Click.Add(fun _ ->
        use dlg = new OpenFileDialog(Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*", Title = "Open a text file")
        if dlg.ShowDialog() = DialogResult.OK then
            try
                input.TextBox.Text <- File.ReadAllText(dlg.FileName, System.Text.Encoding.UTF8)
                input.Status.Text <- "Loaded: " + Path.GetFileName(dlg.FileName)
                runAnalysis ()
            with ex ->
                MessageBox.Show("Could not read the file." + Environment.NewLine + ex.Message, "Text Analyzer",
                                MessageBoxButtons.OK, MessageBoxIcon.Error) |> ignore)

    input.TextBox.KeyDown.Add(fun e ->
        if e.Control && e.KeyCode = Keys.A then
            input.TextBox.SelectAll()
            e.SuppressKeyPress <- true)

    form