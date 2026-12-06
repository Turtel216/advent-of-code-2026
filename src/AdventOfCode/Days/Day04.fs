module AdventOfCode.Days.Day04

// https://adventofcode.com/2026/day/4

open AdventOfCode.Common

let parse (input: string) = Input.lines input

/// The printer repeats `length` instructions, so every known colour in the same
/// position modulo `length` has to agree.
let fits (barcode: string) length =
    let instructions = Array.create length '?'

    barcode
    |> Seq.indexed
    |> Seq.forall (fun (i, colour) ->
        let slot = i % length

        match colour, instructions[slot] with
        | '?', _ -> true
        | _, '?' ->
            instructions[slot] <- colour
            true
        | _, known -> colour = known)

let fewestInstructions (barcode: string) =
    seq { 1 .. barcode.Length } |> Seq.find (fits barcode)

let part1 (input: string) : int64 =
    parse input |> Array.sumBy (fewestInstructions >> int64)

let part2 (input: string) : int64 =
    parse input |> String.concat "" |> fewestInstructions |> int64
