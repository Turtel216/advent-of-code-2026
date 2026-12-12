module AdventOfCode.Days.Day11

// https://adventofcode.com/2026/day/11

open System
open AdventOfCode.Common

type Operation =
    | Add of int64
    | SubtractFrom of int64

type Condition =
    | Always
    | Below of int64
    | Above of int64

type Instruction =
    {
        Operation: Operation
        Condition: Condition
    }

let parseOperation (text: string) =
    match text.Split(' ') with
    | [| "acc"; "="; "acc"; "+"; x |] -> Add(int64 x)
    | [| "acc"; "="; x; "-"; "acc" |] -> SubtractFrom(int64 x)
    | _ -> failwithf "Unknown operation: %s" text

let parseCondition (text: string) =
    match text.Split(' ') with
    | [| "acc"; "<"; y |] -> Below(int64 y)
    | [| "acc"; ">"; y |] -> Above(int64 y)
    | _ -> failwithf "Unknown condition: %s" text

let parseInstruction (line: string) =
    match line.Split(" if ") with
    | [| operation |] ->
        {
            Operation = parseOperation operation
            Condition = Always
        }
    | [| operation; condition |] ->
        {
            Operation = parseOperation operation
            Condition = parseCondition condition
        }
    | _ -> failwithf "Unknown instruction: %s" line

let parse (input: string) =
    Input.lines input |> Array.map parseInstruction

let holds condition acc =
    match condition with
    | Always -> true
    | Below y -> acc < y
    | Above y -> acc > y

let execute acc instruction =
    if holds instruction.Condition acc then
        match instruction.Operation with
        | Add x -> acc + x
        | SubtractFrom x -> x - acc
    else
        acc

let run program item = Array.fold execute item program

let pi = 2026L

let part1 (input: string) = run (parse input) pi

/// Inclusive range of accumulator values.
type Range = int64 * int64

let passing condition : Range list =
    match condition with
    | Always -> [ Int64.MinValue, Int64.MaxValue ]
    | Below y -> [ Int64.MinValue, y - 1L ]
    | Above y -> [ y + 1L, Int64.MaxValue ]

let failing condition : Range list =
    match condition with
    | Always -> []
    | Below y -> [ y, Int64.MaxValue ]
    | Above y -> [ Int64.MinValue, y ]

let intersect ((lo1, hi1): Range) ((lo2, hi2): Range) =
    let lo, hi = max lo1 lo2, min hi1 hi2
    if lo <= hi then Some(lo, hi) else None

let undo operation ((lo, hi): Range) : Range =
    match operation with
    | Add x -> lo - x, hi - x
    | SubtractFrom x -> x - hi, x - lo

let merge (ranges: Range list) =
    let join merged (lo, hi) =
        match merged with
        | (prevLo, prevHi) :: rest when lo <= prevHi + 1L -> (prevLo, max prevHi hi) :: rest
        | _ -> (lo, hi) :: merged

    ranges |> List.sort |> List.fold join [] |> List.rev

/// Every accumulator value before the instruction that lands in one of the targets after it.
let preimage instruction (targets: Range list) =
    [
        for target in targets do
            for allowed in passing instruction.Condition do
                yield! intersect allowed (undo instruction.Operation target) |> Option.toList

            for allowed in failing instruction.Condition do
                yield! intersect allowed target |> Option.toList
    ]
    |> merge

let part2 (input: string) =
    Array.foldBack preimage (parse input) [ pi, pi ]
    |> List.sumBy (fun (lo, hi) -> hi - lo + 1L)
