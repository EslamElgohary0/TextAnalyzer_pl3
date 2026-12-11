module InputPanel

open System.Drawing
open System.Windows.Forms
open Theme
open Widgets

type Parts =
    { Root: Control
      TextBox: TextBox
      IgnoreCommon: CheckBox
      AnalyzeBtn: Button
      OpenBtn: Button
      ClearBtn: Button
      Status: Label }

let create () : Parts =
    let outer, inner = makeCard ()
    let txt = new TextBox(Multiline = true, ScrollBars = ScrollBars.Vertical, AcceptsReturn = true, Font = fInput,
                          BackColor = rgb 255 253 248, ForeColor = ink, BorderStyle = BorderStyle.FixedSingle,
                          Dock = DockStyle.Fill)
    let chkStop = new CheckBox(Text = "Ignore common words (the, is, and ...)", Font = fBody, ForeColor = ink,
                               Dock = DockStyle.Bottom, Height = 32, AutoSize = false)
    let btnAnalyze = makeButton "ANALYZE TEXT" terracotta cream
    let btnOpen = makeButton "Open .txt" ink cream
    let btnClear = makeButton "Clear" borderCol ink
    let btns = makeGrid [ 50.0f; 50.0f ] [ 55.0f; 45.0f ]
    btns.Dock <- DockStyle.Bottom
    btns.Height <- 110
    btns.Padding <- Padding(0, 8, 0, 0)
    btns.Controls.Add(btnAnalyze, 0, 0)
    btns.SetColumnSpan(btnAnalyze, 2)
    btns.Controls.Add(btnOpen, 0, 1)
    btns.Controls.Add(btnClear, 1, 1)
    let status = new Label(Text = "Ready.", Font = fBody, ForeColor = muted, Dock = DockStyle.Bottom,
                           Height = 26, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft)
    inner.Controls.Add txt
    inner.Controls.Add (makeCaption "Your text")
    inner.Controls.Add chkStop
    inner.Controls.Add btns
    inner.Controls.Add status
    { Root = outer :> Control
      TextBox = txt
      IgnoreCommon = chkStop
      AnalyzeBtn = btnAnalyze
      OpenBtn = btnOpen
      ClearBtn = btnClear
      Status = status }