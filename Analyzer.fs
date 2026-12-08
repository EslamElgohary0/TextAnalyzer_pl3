
module Analyzer

open Types
open Tokenizer

let readability (avg: float) =
    match avg with
    | a when a <= 0.0 -> "N/A"
    | a when a <= 10.0 -> "Very Easy"
    | a when a <= 15.0 -> "Easy"
    | a when a <= 20.0 -> "Moderate"
    | a when a <= 25.0 -> "Hard"
    | _ -> "Very Hard"

let analyze (ignoreCommon: bool) (raw: string) : Analysis =
    let text = raw.Replace("\r\n", "\n")
    let words = tokenize text
    let wordCount = List.length words
    let sentenceCount = List.length (splitSentences text)
    let avgSentence =
        if sentenceCount = 0 then 0.0 else float wordCount / float sentenceCount
    let freq =
        words
        |> List.filter (fun w -> not (ignoreCommon && stopWords.Contains(w)))
        |> List.countBy id
        |> List.sortByDescending snd
    { Characters = text.Length
      Words = wordCount
      UniqueWords = words |> List.distinct |> List.length
      Sentences = sentenceCount
      Paragraphs = List.length (splitParagraphs text)
      AvgSentenceLength = avgSentence
      AvgWordLength =
        if wordCount = 0 then 0.0
        else words |> List.averageBy (fun w -> float w.Length)
      LongestWord =
        if wordCount = 0 then "-"
        else words |> List.maxBy (fun w -> w.Length)
      ReadingMinutes = float wordCount / 200.0
      Level = readability avgSentence
      Frequencies = freq }
