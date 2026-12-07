module AdventOfCode.Days.Day07

// https://adventofcode.com/2026/day/7

open System.Collections.Generic
open System.Numerics
open AdventOfCode.Common

type Instruction =
    | At of int * int
    | Offset of from: string * dx: int * dy: int
    | Between of string * string

let parseCoords (text: string) =
    match text.Split ',' with
    | [| x; y |] -> int x, int y
    | _ -> failwith $"Bad coordinates '{text}'"

let parse (input: string) =
    Input.lines input
    |> Array.map (fun line ->
        match line.Split ' ' with
        | [| name; "is"; "at"; coords |] -> name, At(parseCoords coords)
        | [| name; "is"; offset; "from"; other |] ->
            let dx, dy = parseCoords offset
            name, Offset(other, dx, dy)
        | [| name; "is"; "between"; a; "and"; b |] -> name, Between(a, b)
        | _ -> failwith $"Bad line '{line}'")

let halfway (a: int) b =
    if (a + b) % 2 <> 0 then
        failwith $"No whole midpoint between {a} and {b}"

    (a + b) / 2

let locator (instructions: Map<string, Instruction>) =
    let known = Dictionary<string, int * int>()

    let rec locate name =
        match known.TryGetValue name with
        | true, pos -> pos
        | _ ->
            let pos =
                match instructions[name] with
                | At(x, y) -> x, y
                | Offset(other, dx, dy) ->
                    let x, y = locate other
                    x + dx, y + dy
                | Between(a, b) ->
                    let (x1, y1), (x2, y2) = locate a, locate b
                    halfway x1 x2, halfway y1 y2

            known[name] <- pos
            pos

    locate

let part1 (input: string) =
    let x, y = locator (Map.ofArray (parse input)) "SHOVEL"
    $"{x},{y}"

/// A linear equation over location coordinates: sum of Terms = Total.
type Equation =
    {
        Terms: Map<string, bigint>
        Total: bigint
    }

let equation terms total =
    let terms =
        terms
        |> List.fold (fun acc (name, k) -> acc |> Map.change name (fun t -> Some(defaultArg t 0I + k))) Map.empty
        |> Map.filter (fun _ k -> k <> 0I)

    { Terms = terms; Total = total }

let toEquation (axis: int * int -> int) (name, instruction) =
    match instruction with
    | At(x, y) -> equation [ name, 1I ] (bigint (axis (x, y)))
    | Offset(other, dx, dy) -> equation [ name, 1I; other, -1I ] (bigint (axis (dx, dy)))
    | Between(a, b) -> equation [ name, 2I; a, -1I; b, -1I ] 0I

/// a * eq1 + b * eq2, scaled down so the coefficients stay small.
let combine a eq1 b eq2 =
    let scaled k eq = eq.Terms |> Map.map (fun _ c -> k * c)

    let terms =
        scaled b eq2
        |> Map.fold (fun acc name c -> acc |> Map.change name (fun t -> Some(defaultArg t 0I + c))) (scaled a eq1)
        |> Map.filter (fun _ c -> c <> 0I)

    let total = a * eq1.Total + b * eq2.Total

    let g =
        terms.Values
        |> Seq.fold (fun g c -> BigInteger.GreatestCommonDivisor(g, c)) total

    if g.IsZero then
        { Terms = terms; Total = total }
    else
        {
            Terms = terms |> Map.map (fun _ c -> c / g)
            Total = total / g
        }

let eliminate name pivot eq =
    match Map.tryFind name eq.Terms with
    | Some k -> combine pivot.Terms[name] eq -k pivot
    | None -> eq

/// Gaussian elimination, one equation at a time, keeping every pivot row fully reduced.
let addEquation (pivots: Map<string, Equation>) eq =
    let reduced = pivots |> Map.fold (fun eq name pivot -> eliminate name pivot eq) eq

    match Seq.tryHead reduced.Terms with
    | None when reduced.Total <> 0I -> failwith "Contradictory instructions"
    | None -> pivots
    | Some(KeyValue(name, _)) -> pivots |> Map.map (fun _ p -> eliminate name reduced p) |> Map.add name reduced

let solve axis instructions target =
    let pivots =
        instructions |> Seq.map (toEquation axis) |> Seq.fold addEquation Map.empty

    match Map.tryFind target pivots with
    | Some eq when eq.Terms.Count = 1 ->
        let quotient, remainder = BigInteger.DivRem(eq.Total, eq.Terms[target])

        if not remainder.IsZero then
            failwith $"{target} is not at whole coordinates"

        int quotient
    | _ -> failwith $"{target} cannot be pinned down"

let part2 (input: string) =
    let instructions = parse input
    let x, y = solve fst instructions "X", solve snd instructions "X"
    $"{x},{y}"
