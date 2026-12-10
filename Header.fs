module Header

open System.Drawing
open System.Windows.Forms
open Theme

let create () : Control =
    let header = new Panel(Dock = DockStyle.Top, Height = 84, BackColor = ink)
    let stripe = new Panel(Dock = DockStyle.Bottom, Height = 4, BackColor = terracotta)
    let title = new Label(Text = "Text Analyzer", Font = fTitle, ForeColor = cream, Dock = DockStyle.Fill,
                          AutoSize = false, TextAlign = ContentAlignment.MiddleLeft, Padding = Padding(24, 0, 0, 0))
    let tagline = new Label(Text = "words · sentences · paragraphs · frequency · readability", Font = fBody,
                            ForeColor = rgb 168 180 186, Dock = DockStyle.Right, Width = 480, AutoSize = false,
                            TextAlign = ContentAlignment.MiddleRight, Padding = Padding(0, 0, 24, 0))
    header.Controls.Add title
    header.Controls.Add tagline
    header.Controls.Add stripe
    header :> Control