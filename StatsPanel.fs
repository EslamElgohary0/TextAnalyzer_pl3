module StatsPanel

open System
open System.Drawing
open System.Windows.Forms
open Theme
open Widgets
open Types

type Parts =
    { Root: Control
      Update: Analysis -> unit
      Reset: unit -> unit }

let levelColor (level: string) =
    match level with
    | "Very Easy" | "Easy" -> sage
    | "Moderate" -> mustardDark
    | "Hard" | "Very Hard" -> terracotta
    | _ -> muted

let create () : Parts =
    let tiles = makeGrid [ 33.33f; 33.33f; 33.33f ] [ 50.0f; 50.0f ]
    let tWords, vWords = makeTile "Words" terracotta
    let tSent, vSent = makeTile "Sentences" sage
    let tPara, vPara = makeTile "Paragraphs" mustard
    let tChars, vChars = makeTile "Characters" ink
    let tUniq, vUniq = makeTile "Unique words" terracotta
    let tAvg, vAvg = makeTile "Avg sentence length" sage
    [ tWords; tSent; tPara; tChars; tUniq; tAvg ]
    |> List.iteri (fun i t -> tiles.Controls.Add(t, i % 3, i / 3))

    let rdOuter, rdInner = makeCard ()
    rdInner.Padding <- Padding(16, 8, 16, 8)
    let lblLevel = new Label(Text = "—", Font = fLevel, ForeColor = muted, Dock = DockStyle.Fill,
                             AutoSize = false, TextAlign = ContentAlignment.MiddleLeft)
    let lvlBox = new Panel(Dock = DockStyle.Left, Width = 230)
    lvlBox.Controls.Add lblLevel
    lvlBox.Controls.Add (makeCaption "Readability")
    let lblDetails = new Label(Text = "Analyze a text to see readability details.", Font = fBody, ForeColor = ink,
                               Dock = DockStyle.Fill, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft)
    rdInner.Controls.Add lblDetails
    rdInner.Controls.Add lvlBox

    let root = makeGrid [ 100.0f ] [ 66.0f; 34.0f ]
    root.Controls.Add(tiles, 0, 0)
    root.Controls.Add(rdOuter, 0, 1)

    let reset () =
        for v in [ vWords; vSent; vPara; vChars; vUniq; vAvg ] do v.Text <- "0"
        lblLevel.Text <- "—"
        lblLevel.ForeColor <- muted
        lblDetails.Text <- "Analyze a text to see readability details."

    let update (a: Analysis) =
        vWords.Text <- string a.Words
        vSent.Text <- string a.Sentences
        vPara.Text <- string a.Paragraphs
        vChars.Text <- string a.Characters
        vUniq.Text <- string a.UniqueWords
        vAvg.Text <- f1 a.AvgSentenceLength
        lblLevel.Text <- a.Level
        lblLevel.ForeColor <- levelColor a.Level
        lblDetails.Text <-
            "Average word length: " + f1 a.AvgWordLength + " letters" + Environment.NewLine
            + "Reading time: about " + f1 (max 0.1 a.ReadingMinutes) + " min  ·  Longest word: " + a.LongestWord

    { Root = root :> Control; Update = update; Reset = reset }