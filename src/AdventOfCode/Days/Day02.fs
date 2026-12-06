module AdventOfCode.Days.Day02

// https://adventofcode.com/2026/day/2

open AdventOfCode.Common

let colours = "roygbv"

let parse (input: string) =
    Input.normalize input |> Seq.map colours.IndexOf |> Array.ofSeq

let distance from target =
    (target - from + colours.Length - 1) % colours.Length + 1

let travel program =
    program
    |> Array.fold (fun (position, total) target -> target, total + int64 (distance position target)) (0, 0L)
    |> snd

let part1 (input: string) : int64 = parse input |> travel

let rearrange program =
    let remaining = Array.zeroCreate colours.Length

    for colour in program do
        remaining[colour] <- remaining[colour] + 1

    let furthestFrom position =
        seq { colours.Length .. -1 .. 1 }
        |> Seq.map (fun step -> (position + step) % colours.Length)
        |> Seq.find (fun colour -> remaining[colour] > 0)

    program
    |> Array.scan
        (fun position _ ->
            let next = furthestFrom position
            remaining[next] <- remaining[next] - 1
            next)
        0
    |> Array.tail

let part2 (input: string) : int64 = parse input |> rearrange |> travel
