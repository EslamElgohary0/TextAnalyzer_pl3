module Analyzer

open System
open Types
open Tokenizer

/// Words read per minute, used for the reading-time estimate.
let private wordsPerMinute = 200.0

/// Maps the average sentence length (in words) to a readability level.
let readability (avgSentenceLength: float) : string =
    match avgSentenceLength with
    | x when x <= 8.0 -> "Very Easy"
    | x when x <= 12.0 -> "Easy"
    | x when x <= 16.0 -> "Medium"
    | x when x <= 22.0 -> "Hard"
    | _ -> "Very Hard"

/// Builds the word-frequency list, most frequent first.
/// Ties are broken alphabetically so the order is stable.
let private frequencies (removeStopWords: bool) (words: string list) : (string * int) list =
    words
    |> List.filter (fun w -> not removeStopWords || not (stopWords.Contains w))
    |> List.countBy id
    |> List.sortBy fst
    |> List.sortByDescending snd

/// Analyzes a text and returns the full Analysis record.
/// When removeStopWords is true, stop words are left out of the frequency list only.
let analyze (removeStopWords: bool) (text: string) : Analysis =
    let words = tokenize text
    let sentences = splitSentences text
    let paragraphs = splitParagraphs text

    let wordCount = List.length words
    let sentenceCount = List.length sentences
    let paragraphCount = List.length paragraphs

    let avgSentenceLength =
        if sentenceCount = 0 then 0.0
        else float wordCount / float sentenceCount

    let avgWordLength =
        if wordCount = 0 then 0.0
        else words |> List.averageBy (fun w -> float w.Length)

    let longestWord =
        match words with
        | [] -> ""
        | _ -> words |> List.maxBy String.length

    { Characters = text.Length
      Words = wordCount
      UniqueWords = words |> List.distinct |> List.length
      Sentences = sentenceCount
      Paragraphs = paragraphCount
      AvgSentenceLength = avgSentenceLength
      AvgWordLength = avgWordLength
      LongestWord = longestWord
      ReadingMinutes = float wordCount / wordsPerMinute
      Level = readability avgSentenceLength
      Frequencies = frequencies removeStopWords words }
