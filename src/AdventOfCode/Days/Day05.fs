module AdventOfCode.Days.Day05

// https://adventofcode.com/2026/day/5

open System.Text.RegularExpressions

type Button =
    | Append of string
    | Multiply of bigint
    | Divide of bigint
    | Replace of string * string
    | Octal
    | Backspace

let parseButton (label: string) =
    match label with
    | "oct" -> Octal
    | "bksp" -> Backspace
    | _ when label.StartsWith '*' -> Multiply(bigint.Parse label[1..])
    | _ when label.StartsWith '/' -> Divide(bigint.Parse label[1..])
    | _ when label.Contains "->" ->
        match label.Split "->" with
        | [| from; into |] -> Replace(from, into)
        | _ -> failwith $"Bad button [{label}]"
    | _ -> Append label

let parse (input: string) =
    Regex.Matches(input, @"\[([^\]]+)\]")
    |> Seq.map (fun m -> parseButton m.Groups[1].Value)
    |> List.ofSeq

let rec toOctal (n: bigint) =
    if n < 8I then
        string n
    else
        toOctal (n / 8I) + string (n % 8I)

let press (display: bigint) button =
    let digits = string display

    match button with
    | Append a when display.IsZero -> bigint.Parse a
    | Append a -> bigint.Parse(digits + a)
    | Multiply a -> display * a
    | Divide a -> display / a
    | Replace(from, into) -> bigint.Parse(digits.Replace(from, into))
    | Octal -> bigint.Parse(toOctal display)
    | Backspace when digits.Length = 1 -> 0I
    | Backspace -> bigint.Parse digits[.. digits.Length - 2]

/// Successive sets of newly reachable values, one press further each time.
let layers press buttons =
    let next (seen, frontier) =
        let fresh =
            set
                [
                    for display in frontier do
                        for button in buttons -> press display button
                ]
            - seen

        Some(frontier, (seen + fresh, fresh))

    Seq.unfold next (set [ 0I ], set [ 0I ])

let reachable presses buttons =
    layers press buttons |> Seq.take (presses + 1) |> Set.unionMany

let pressFourDigits display button =
    let next = press display button
    if next > 9999I then display else next

let part1 (input: string) = parse input |> reachable 3 |> Seq.sum

let part2 (input: string) =
    parse input
    |> layers pressFourDigits
    |> Seq.takeWhile (not << Set.isEmpty)
    |> Set.unionMany
    |> Seq.sum
