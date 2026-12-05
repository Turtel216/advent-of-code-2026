/// Helpers for parsing puzzle input.
module AdventOfCode.Common.Input

open System
open System.Text.RegularExpressions

/// Normalises line endings, drops leading blank lines (handy for multi-line example literals in tests)
/// and strips trailing whitespace. Leading spaces are kept, as they can be significant.
let normalize (input: string) =
    input.Replace("\r\n", "\n").TrimStart('\n').TrimEnd()

/// Splits the input into lines.
let lines (input: string) = (normalize input).Split('\n')

/// Splits the input into blocks separated by blank lines.
let blocks (input: string) =
    (normalize input).Split("\n\n") |> Array.map _.Split('\n')

/// Extracts every (possibly negative) integer in the text.
let ints (text: string) =
    Regex.Matches(text, @"-?\d+") |> Seq.map (_.Value >> int) |> Array.ofSeq

/// Extracts every (possibly negative) 64-bit integer in the text.
let int64s (text: string) =
    Regex.Matches(text, @"-?\d+") |> Seq.map (_.Value >> int64) |> Array.ofSeq

/// Splits on any of the given separators, dropping empty entries.
let split (separators: string) (text: string) =
    text.Split(separators.ToCharArray(), StringSplitOptions.RemoveEmptyEntries ||| StringSplitOptions.TrimEntries)
