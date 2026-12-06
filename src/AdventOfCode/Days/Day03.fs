module AdventOfCode.Days.Day03

// https://adventofcode.com/2026/day/3

open AdventOfCode.Common

let parse (input: string) = Grid.parse input

/// Each square is yielded once, as a corner and the one side vector out of it
/// that points down and not to the left, turning that side gives the other two corners.
let squares (grid: char[,]) =
    let isTree pos = Grid.tryGet grid pos = Some '#'
    let trees = Grid.findAll ((=) '#') grid |> Array.ofSeq

    seq {
        for corner in trees do
            for next in trees do
                let dr, dc = fst next - fst corner, snd next - snd corner

                if dr > 0 && dc >= 0 then
                    let turn = (-dc, dr)

                    if isTree (Grid.add next turn) && isTree (Grid.add corner turn) then
                        yield corner, (dr, dc)
    }

let part1 (input: string) : int64 =
    parse input
    |> squares
    |> Seq.filter (fun (_, (_, dc)) -> dc = 0)
    |> Seq.length
    |> int64

let part2 (input: string) : int64 =
    parse input |> squares |> Seq.length |> int64
