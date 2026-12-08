module AdventOfCode.Days.Day08

// https://adventofcode.com/2026/day/8

open System
open System.Text
open AdventOfCode.Common

type Parameters =
    {
        Seed: string
        Start: int64
        Length: int
    }

let parse (input: string) =
    let value (line: string) =
        line.Substring(line.IndexOf ':' + 1).Trim()

    match Input.lines input |> Array.map value with
    | [| seed; start; length |] ->
        {
            Seed = seed
            Start = int64 start
            Length = int length
        }
    | _ -> failwith "Expected seed, password start and password length"

/// Extends the seed step by step until it is at least `length` letters long.
let extend length (seed: string) =
    let text = StringBuilder seed
    let mutable step = 1

    while text.Length < length do
        for i in 2 * step - 2 .. -1 .. step - 1 do
            text.Append text[i] |> ignore

        step <- step + 1

    text.ToString()

/// Letters added before step n: 1 + 2 + ... + (n - 1).
let addedBefore (n: int64) = n * (n - 1L) / 2L

/// The step that adds the letter `r` places past the end of the seed.
let stepAdding (r: int64) =
    let mutable n = int64 ((1.0 + Math.Sqrt(1.0 + 8.0 * float r)) / 2.0)

    while addedBefore n > r do
        n <- n - 1L

    while addedBefore (n + 1L) <= r do
        n <- n + 1L

    n

/// The letter at zero-based index i, found by following copies back into the seed.
let rec letterAt (seed: string) (i: int64) =
    if i < int64 seed.Length then
        seed[int i]
    else
        let r = i - int64 seed.Length
        let n = stepAdding r
        letterAt seed (2L * n - 2L - (r - addedBefore n))

let password offset (input: string) =
    let p = parse input
    let start = p.Start - 1L + offset

    String.init p.Length (fun j -> string (letterAt p.Seed (start + int64 j)))

let part1 (input: string) = password 0L input

let part2 (input: string) = password 100_000_000_000_000L input
