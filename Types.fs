module Types

type Analysis =
    { Characters: int
      Words: int
      UniqueWords: int
      Sentences: int
      Paragraphs: int
      AvgSentenceLength: float
      AvgWordLength: float
      LongestWord: string
      ReadingMinutes: float
      Level: string
      Frequencies: (string * int) list }