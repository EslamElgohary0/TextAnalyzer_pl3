module FrequencyPanel

open System.Drawing
open System.Windows.Forms
open Theme
open Widgets
open Types

type Parts =
    { Root: Control
      Update: Analysis -> unit
      Reset: unit -> unit }

let create () : Parts =
    let lv = new ListView(View = View.Details, FullRowSelect = true, HeaderStyle = ColumnHeaderStyle.Nonclickable,
                          BorderStyle = BorderStyle.None, Dock = DockStyle.Fill, Font = fBody,
                          BackColor = card, ForeColor = ink)
    lv.Columns.Add("#", 50) |> ignore
    lv.Columns.Add("Word", 160) |> ignore
    lv.Columns.Add("Count", 70) |> ignore
    lv.Columns.Add("Share", 70) |> ignore
    let lsOuter, lsInner = makeCard ()
    lsInner.Controls.Add lv
    lsInner.Controls.Add (makeCaption "Word frequency")

    let chart = new Panel(Dock = DockStyle.Fill, BackColor = card)
    enableDoubleBuffer chart
    let chOuter, chInner = makeCard ()
    chInner.Controls.Add chart
    chInner.Controls.Add (makeCaption "Top words")

    let top : (string * int) list ref = ref []
    chart.Resize.Add(fun _ -> chart.Invalidate())
    chart.Paint.Add(fun e ->
        let g = e.Graphics
        g.SmoothingMode <- System.Drawing.Drawing2D.SmoothingMode.AntiAlias
        g.TextRenderingHint <- System.Drawing.Text.TextRenderingHint.ClearTypeGridFit
        match List.truncate 8 top.Value with
        | [] ->
            let msg = "Your top words will appear here"
            let sz = g.MeasureString(msg, fEmpty)
            g.DrawString(msg, fEmpty, mutedBrush, (float32 chart.Width - sz.Width) / 2.0f, (float32 chart.Height - sz.Height) / 2.0f)
        | data ->
            let maxCount = data |> List.map snd |> List.max
            let rowH = min 44.0f (float32 chart.Height / 8.0f)
            let labelW = 96.0f
            let maxBar = float32 chart.Width - labelW - 70.0f
            use sfR = new StringFormat(Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center,
                                       Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap)
            use sfL = new StringFormat(LineAlignment = StringAlignment.Center)
            data
            |> List.iteri (fun i (word, count) ->
                let y = float32 i * rowH
                let barH = rowH * 0.55f
                let w = max 4.0f (maxBar * float32 count / float32 maxCount)
                g.DrawString(word, fBody, inkBrush, RectangleF(0.0f, y, labelW, rowH), sfR)
                use b = new SolidBrush(palette.[i % palette.Length])
                g.FillRectangle(b, labelW + 12.0f, y + (rowH - barH) / 2.0f, w, barH)
                g.DrawString(string count, fBody, inkBrush, RectangleF(labelW + 18.0f + w, y, 60.0f, rowH), sfL)))

    let root = makeGrid [ 52.0f; 48.0f ] [ 100.0f ]
    root.Controls.Add(lsOuter, 0, 0)
    root.Controls.Add(chOuter, 1, 0)

    let reset () =
        lv.Items.Clear()
        top.Value <- []
        chart.Invalidate()

    let update (a: Analysis) =
        let total = a.Frequencies |> List.sumBy snd
        lv.BeginUpdate()
        lv.Items.Clear()
        a.Frequencies
        |> List.iteri (fun i (w, c) ->
            let pct = if total = 0 then 0.0 else 100.0 * float c / float total
            lv.Items.Add(new ListViewItem([| string (i + 1); w; string c; f1 pct + "%" |])) |> ignore)
        lv.EndUpdate()
        top.Value <- a.Frequencies
        chart.Invalidate()

    { Root = root :> Control; Update = update; Reset = reset }