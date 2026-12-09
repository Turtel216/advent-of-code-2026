module AdventOfCode.Days.Day09

// https://adventofcode.com/2026/day/9

open System.Collections.Generic
open AdventOfCode.Common

type Shape =
    {
        Symbol: char
        Connects: Grid.Pos list
        Cost: int64
    }

let shapes =
    [
        {
            Symbol = '|'
            Connects = [ Grid.up; Grid.down ]
            Cost = 2L
        }
        {
            Symbol = '-'
            Connects = [ Grid.left; Grid.right ]
            Cost = 3L
        }
        {
            Symbol = 'F'
            Connects = [ Grid.down; Grid.right ]
            Cost = 5L
        }
        {
            Symbol = '7'
            Connects = [ Grid.down; Grid.left ]
            Cost = 7L
        }
        {
            Symbol = 'L'
            Connects = [ Grid.up; Grid.right ]
            Cost = 11L
        }
        {
            Symbol = 'J'
            Connects = [ Grid.up; Grid.left ]
            Cost = 13L
        }
    ]

let candidates tile =
    match tile with
    | '#' -> []
    | '.' -> shapes
    | symbol -> shapes |> List.filter (fun s -> s.Symbol = symbol)

let connects dir shape = List.contains dir shape.Connects

let opposite ((dr, dc): Grid.Pos) : Grid.Pos = (-dr, -dc)

/// A shape fits if every neighbour can agree with it about whether they are connected.
let fits (board: Shape list[,]) pos shape =
    Grid.directions4
    |> Array.forall (fun dir ->
        let wanted = connects dir shape

        match Grid.tryGet board (Grid.add pos dir) with
        | None
        | Some [] -> not wanted
        | Some neighbour -> neighbour |> List.exists (fun s -> connects (opposite dir) s = wanted))

let deduce (grid: char[,]) =
    let board = Array2D.map candidates grid
    let pending = Queue(Grid.cells board |> Seq.map fst)

    while pending.Count > 0 do
        let (r, c) as pos = pending.Dequeue()
        let before = board[r, c]
        let after = before |> List.filter (fits board pos)

        if after.Length < before.Length then
            board[r, c] <- after
            Grid.neighbours4 board pos |> Seq.iter pending.Enqueue

    board

let printTime board =
    Grid.cells board
    |> Seq.sumBy (fun ((r, c), options) ->
        match options with
        | [ shape ] -> shape.Cost * int64 (1 + r + 1000 * c)
        | _ -> 0L)

let part1 (input: string) = Grid.parse input |> deduce |> printTime

type Link =
    | Unknown
    | On
    | Off

/// The board as a graph: tiles are numbered row by row, links join neighbouring traces.
type Board =
    {
        Height: int
        Width: int
        Pairs: (int * int)[]
        Incident: int list[]
        Traces: int
    }

type State =
    {
        Links: Link[]
        /// For a tile at the end of a partial path, the tile at its other end.
        Ends: int[]
        /// For a tile at the end of a partial path, how many tiles the path covers.
        Sizes: int[]
        mutable Closed: bool
    }

    member s.Copy() =
        {
            Links = Array.copy s.Links
            Ends = Array.copy s.Ends
            Sizes = Array.copy s.Sizes
            Closed = s.Closed
        }

exception Contradiction

let position board tile : Grid.Pos =
    (tile / board.Width, tile % board.Width)

let otherEnd board link tile =
    let a, b = board.Pairs[link]
    if a = tile then b else a

let direction board link tile =
    let r1, c1 = position board tile
    let r2, c2 = position board (otherEnd board link tile)
    (r2 - r1, c2 - c1)

let toBoard (grid: char[,]) =
    let height, width = Array2D.length1 grid, Array2D.length2 grid
    let tile (r, c) = r * width + c

    let isTrace pos =
        Grid.tryGet grid pos |> Option.exists ((<>) '#')

    let pairs =
        [|
            for pos, _ in Grid.cells grid do
                for dir in [ Grid.right; Grid.down ] do
                    let next = Grid.add pos dir

                    if isTrace pos && isTrace next then
                        yield tile pos, tile next
        |]

    let incident = Array.create (height * width) []

    pairs
    |> Array.iteri (fun i (a, b) ->
        incident[a] <- i :: incident[a]
        incident[b] <- i :: incident[b])

    {
        Height = height
        Width = width
        Pairs = pairs
        Incident = incident
        Traces = Grid.findAll ((<>) '#') grid |> Seq.length
    }

let rec decide board state (pending: Queue<int>) link value =
    match state.Links[link] with
    | current when current = value -> ()
    | Unknown ->
        state.Links[link] <- value
        let a, b = board.Pairs[link]

        if value = On then
            join board state pending a b

        pending.Enqueue a
        pending.Enqueue b
    | _ -> raise Contradiction

and join board state pending a b =
    let endA, endB = state.Ends[a], state.Ends[b]

    if endA = b then
        if state.Sizes[endA] = board.Traces then
            state.Closed <- true
        else
            raise Contradiction
    else
        let size = state.Sizes[endA] + state.Sizes[endB]
        state.Ends[endA] <- endB
        state.Ends[endB] <- endA
        state.Sizes[endA] <- size
        state.Sizes[endB] <- size

        if size < board.Traces then
            board.Incident[endA]
            |> List.tryFind (fun link -> state.Links[link] = Unknown && otherEnd board link endA = endB)
            |> Option.iter (fun link -> decide board state pending link Off)

let linksWhere board state value tile =
    board.Incident[tile] |> List.filter (fun link -> state.Links[link] = value)

/// Every trace needs exactly two connections.
let propagate board state (pending: Queue<int>) =
    while pending.Count > 0 do
        let tile = pending.Dequeue()
        let on = (linksWhere board state On tile).Length
        let unknown = linksWhere board state Unknown tile

        match on, unknown.Length with
        | on, free when on > 2 || on + free < 2 -> raise Contradiction
        | 2, _ -> unknown |> List.iter (fun link -> decide board state pending link Off)
        | on, free when on + free = 2 -> unknown |> List.iter (fun link -> decide board state pending link On)
        | _ -> ()

let assign board state link value =
    let pending = Queue()
    decide board state pending link value
    propagate board state pending

/// Prefer extending a path from one of its ends, which keeps the guesses local.
let nextGuess board state =
    let isPathEnd tile =
        (linksWhere board state On tile).Length = 1

    let unknown =
        [| 0 .. board.Pairs.Length - 1 |]
        |> Array.filter (fun l -> state.Links[l] = Unknown)

    unknown
    |> Array.tryFind (fun l ->
        let a, b = board.Pairs[l]
        isPathEnd a || isPathEnd b)
    |> Option.orElse (Array.tryHead unknown)

let rec search board state =
    match nextGuess board state with
    | None -> if state.Closed then Some state else None
    | Some link ->
        [ On; Off ]
        |> List.tryPick (fun value ->
            let next = state.Copy()

            try
                assign board next link value
                search board next
            with Contradiction ->
                None)

let repair (grid: char[,]) =
    let board = toBoard grid

    let state =
        {
            Links = Array.create board.Pairs.Length Unknown
            Ends = Array.init (board.Height * board.Width) id
            Sizes = Array.create (board.Height * board.Width) 1
            Closed = false
        }

    let pending = Queue()

    for (r, c), tile in Grid.cells grid do
        let index = r * board.Width + c

        match candidates tile with
        | [ shape ] ->
            for link in board.Incident[index] do
                let value =
                    if connects (direction board link index) shape then
                        On
                    else
                        Off

                decide board state pending link value
        | _ -> ()

        if tile <> '#' then
            pending.Enqueue index

    propagate board state pending

    let solved =
        search board state
        |> Option.defaultWith (fun () -> failwith "The board cannot be repaired")

    Array2D.init board.Height board.Width (fun r c ->
        let index = r * board.Width + c

        let dirs =
            linksWhere board solved On index
            |> List.map (fun link -> direction board link index)
            |> set

        shapes |> List.filter (fun shape -> set shape.Connects = dirs))

let part2 (input: string) = Grid.parse input |> repair |> printTime
