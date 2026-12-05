module AdventOfCode.Days.Day01

// https://adventofcode.com/2026/day/1

open AdventOfCode.Common

let parse (input: string) = Input.int64s input

let productOfTopThree sortByCount ids =
    ids
    |> Array.countBy id
    |> sortByCount snd
    |> Array.take 3
    |> Array.map fst
    |> Array.reduce (*)

let part1 (input: string) : int64 =
    parse input |> productOfTopThree Array.sortByDescending

let part2 (input: string) : int64 =
    parse input |> productOfTopThree Array.sortBy
