module Tokenizer

open System
open System.Text.RegularExpressions

let stopWords =
    set [ "the"; "a"; "an"; "and"; "or"; "but"; "of"; "to"; "in"; "on"; "at"; "for"; "with"; "by"; "from"
          "is"; "are"; "was"; "were"; "be"; "it"; "this"; "that"; "as"; "not"; "i"; "you"; "he"; "she"; "we"; "they"
          "في"; "من"; "على"; "إلى"; "عن"; "مع"; "هذا"; "هذه"; "و"; "أن"; "ما"; "لا" ]

let isWordChar (c: char) =
    match c with
    | _ when Char.IsLetterOrDigit c -> true
    | '\'' | '’' | '-' -> true
    | _ -> false

let tokenize (text: string) : string list =
    let cleaned =
        text
        |> Seq.map (fun c -> if isWordChar c then c else ' ')
        |> Seq.toArray
    let joined = System.String(cleaned)
    joined.Split([| ' ' |], StringSplitOptions.RemoveEmptyEntries)
    |> Seq.map (fun w -> w.Trim([| '\''; '’'; '-' |]).ToLowerInvariant())
    |> Seq.filter (fun w -> w <> "")
    |> Seq.toList

let splitSentences (text: string) : string list =
    let n = text.Length
    let isEnd i =
        match text.[i] with
        | '.' | '!' | '?' | '؟' | '…' -> i + 1 >= n || not (Char.IsLetterOrDigit text.[i + 1])
        | _ -> false
    let sb = System.Text.StringBuilder()
    [ for i in 0 .. n - 1 do
        sb.Append(text.[i]) |> ignore
        if isEnd i then
            yield sb.ToString()
            sb.Clear() |> ignore
      if sb.Length > 0 then yield sb.ToString() ]
    |> List.map (fun s -> s.Trim())
    |> List.filter (fun s -> Seq.exists (fun c -> Char.IsLetterOrDigit c) s)

let splitParagraphs (text: string) : string list =
    let byBlankLine =
        Regex.Split(text, @"\n\s*\n")
        |> Array.map (fun p -> p.Trim())
        |> Array.filter (fun p -> p <> "")
        |> Array.toList
    match byBlankLine with
    | [ single ] ->
        single.Split('\n')
        |> Array.map (fun l -> l.Trim())
        |> Array.filter (fun l -> l <> "")
        |> Array.toList
    | many -> many