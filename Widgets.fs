module Widgets

open System.Drawing
open System.Globalization
open System.Windows.Forms
open Theme

let f1 (x: float) = x.ToString("0.0", CultureInfo.InvariantCulture)

let enableDoubleBuffer (c: Control) =
    let flags = System.Reflection.BindingFlags.Instance ||| System.Reflection.BindingFlags.NonPublic
    typeof<Control>.GetProperty("DoubleBuffered", flags).SetValue(c, box true, null)

let makeGrid (cols: float32 list) (rows: float32 list) =
    let t = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = cols.Length, RowCount = rows.Length)
    for c in cols do t.ColumnStyles.Add(ColumnStyle(SizeType.Percent, c)) |> ignore
    for r in rows do t.RowStyles.Add(RowStyle(SizeType.Percent, r)) |> ignore
    t

let makeCard () =
    let outer = new Panel(BackColor = borderCol, Padding = Padding(1), Dock = DockStyle.Fill, Margin = Padding(8))
    let inner = new Panel(BackColor = card, Dock = DockStyle.Fill, Padding = Padding(16))
    outer.Controls.Add inner
    outer, inner

let makeCaption (text: string) =
    new Label(Text = text.ToUpper(), Font = fCap, ForeColor = muted, Dock = DockStyle.Top,
              Height = 26, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft)

let makeButton (text: string) (back: Color) (fore: Color) =
    let b = new Button(Text = text, FlatStyle = FlatStyle.Flat, BackColor = back, ForeColor = fore,
                       Font = fBtn, Cursor = Cursors.Hand, Dock = DockStyle.Fill, Margin = Padding(4))
    b.FlatAppearance.BorderSize <- 0
    b.FlatAppearance.MouseOverBackColor <- ControlPaint.Dark(back, 0.08f)
    b

let makeTile (caption: string) (accent: Color) =
    let p = new Panel(Dock = DockStyle.Fill, BackColor = card, Margin = Padding(8))
    let cap = new Label(Text = caption, Font = fBody, ForeColor = muted, Dock = DockStyle.Fill,
                        AutoSize = false, TextAlign = ContentAlignment.TopLeft, Padding = Padding(16, 2, 0, 0))
    let value = new Label(Text = "0", Font = fBig, ForeColor = ink, Dock = DockStyle.Top, Height = 62,
                          AutoSize = false, TextAlign = ContentAlignment.BottomLeft, Padding = Padding(16, 0, 0, 0))
    let bar = new Panel(Dock = DockStyle.Left, Width = 5, BackColor = accent)
    p.Controls.Add cap
    p.Controls.Add value
    p.Controls.Add bar
    p, value