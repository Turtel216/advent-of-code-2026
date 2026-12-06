module AdventOfCode.Days.Day06

// https://adventofcode.com/2026/day/6

open AdventOfCode.Common

let parse (input: string) =
    [
        for line in Input.lines input do
            match line.Split '-' with
            | [| light; others |] ->
                for other in others.Split ',' do
                    yield int light, int other
                    yield int other, int light
            | _ -> failwith $"Bad line '{line}'"
    ]
    |> List.groupBy fst
    |> List.map (fun (light, wires) -> light, wires |> List.map snd |> List.distinct)
    |> Map.ofList

let distancesFrom (wiring: Map<int, int list>) start =
    let rec spread distances frontier steps =
        if List.isEmpty frontier then
            distances
        else
            let next =
                frontier
                |> List.collect (fun light -> wiring[light])
                |> List.distinct
                |> List.filter (fun light -> not (Map.containsKey light distances))

            let distances =
                next |> List.fold (fun acc light -> Map.add light (steps + 1) acc) distances

            spread distances next (steps + 1)

    spread (Map.ofList [ start, 0 ]) [ start ] 0

/// Grid positions of every light, with an arbitrary corner at (0, 0).
let layout wiring : Map<int, Grid.Pos> =
    let corners =
        wiring
        |> Map.filter (fun _ wires -> List.length wires = 2)
        |> Map.keys
        |> List.ofSeq

    let origin = corners.Head
    let fromOrigin = distancesFrom wiring origin
    let neighbour = corners.Tail |> List.minBy (fun corner -> fromOrigin[corner])
    let fromNeighbour = distancesFrom wiring neighbour
    let side = fromOrigin[neighbour]

    wiring
    |> Map.map (fun light _ ->
        let a, b = fromOrigin[light], fromNeighbour[light]
        (a + b - side) / 2, (a - b + side) / 2)

let middle positions =
    let edge = positions |> Map.values |> Seq.map fst |> Seq.max
    positions |> Map.findKey (fun _ pos -> pos = (edge / 2, edge / 2))

let sub ((r1, c1): Grid.Pos) ((r2, c2): Grid.Pos) : Grid.Pos = (r1 - r2, c1 - c2)

let locate anchors light (positions: Map<int, Grid.Pos>) =
    match anchors with
    | [ (a, (ax, ay)); (b, targetB); (c, targetC) ] ->
        let ur, uc = sub positions[b] positions[a]
        let vr, vc = sub positions[c] positions[a]
        let pr, pc = sub positions[light] positions[a]
        let ux, uy = sub targetB (ax, ay)
        let vx, vy = sub targetC (ax, ay)
        let det = ur * vc - vr * uc
        let alpha, beta = pr * vc - vr * pc, ur * pc - pr * uc
        ax + (alpha * ux + beta * vx) / det, ay + (alpha * uy + beta * vy) / det
    | _ -> failwith "Expected three anchors"

let part1 (input: string) : int64 =
    parse input |> layout |> middle |> int64

let anchors = [ 1, (47, 30); 2, (29, 59); 3, (56, 35) ]

let part2 (input: string) =
    let x, y = parse input |> layout |> locate anchors 2026
    $"{x},{y}"
