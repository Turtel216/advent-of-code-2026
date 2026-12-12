module AdventOfCode.Days.Day12

// https://adventofcode.com/2026/day/12

open System
open System.Collections.Generic
open AdventOfCode.Common

type Room = { Layout: char[,]; Walls: char[,] }

let parse (input: string) =
    let lines = Input.lines input |> Array.filter (String.IsNullOrWhiteSpace >> not)
    let size = lines[1].Length

    let grid (rows: string[]) =
        Array2D.init size size (fun r c -> rows[r][c])

    lines
    |> Array.chunkBySize (1 + 2 * size)
    |> Array.map (fun chunk ->
        chunk[0][6],
        {
            Layout = grid chunk[1..size]
            Walls = grid chunk[size + 1 ..]
        })
    |> Map.ofArray

/// Sides are numbered like Grid.directions4: up, right, down, left.
let up, right, down, left = 0, 1, 2, 3

let opposite side = (side + 2) % 4

/// Every door sits in the middle of its side, at any scale.
let door size side : Grid.Pos =
    let middle = size / 2
    let dr, dc = Grid.directions4[side]
    middle + dr * middle, middle + dc * middle

let unreachable = Int64.MaxValue / 4L

/// How a room deployed to some depth looks from outside: the steps between the doors in the middle
/// of its sides, from anywhere along its left or right wall to each door, and from wall to wall.
type Summary =
    {
        Between: int64[,]
        FromLeft: int64[]
        FromRight: int64[]
        Across: int64
    }

let stepsFrom (walls: char[,]) start =
    let steps = Dictionary<Grid.Pos, int64>()
    steps[start] <- 0L
    let queue = Queue [ start ]

    while queue.Count > 0 do
        let pos = queue.Dequeue()

        for (r, c) as next in Grid.neighbours4 walls pos do
            if walls[r, c] = '.' && not (steps.ContainsKey next) then
                steps[next] <- steps[pos] + 1L
                queue.Enqueue next

    steps

let mundane (room: Room) =
    let size = Array2D.length1 room.Walls

    let fromDoors = Array.init 4 (door size >> stepsFrom room.Walls)

    let between =
        Array2D.init 4 4 (fun a b ->
            match fromDoors[a].TryGetValue(door size b) with
            | true, steps -> steps
            | _ -> unreachable)

    {
        Between = between
        FromLeft = Array.init 4 (fun side -> between[left, side])
        FromRight = Array.init 4 (fun side -> between[right, side])
        Across = between[left, right]
    }

/// Shortest paths between the doors of the rooms laid out in a recursive deployment.
let shortestPaths (layout: char[,]) (summaries: Map<char, Summary>) sources =
    let steps = Dictionary<Grid.Pos * int, int64>()
    let queue = PriorityQueue<Grid.Pos * int, int64>()

    let distance doorway =
        match steps.TryGetValue doorway with
        | true, known -> known
        | _ -> unreachable

    let relax doorway cost =
        if cost < distance doorway then
            steps[doorway] <- cost
            queue.Enqueue(doorway, cost)

    for doorway, cost in sources do
        relax doorway cost

    let mutable doorway = Unchecked.defaultof<_>
    let mutable cost = 0L

    while queue.TryDequeue(&doorway, &cost) do
        let ((r, c) as pos), side = doorway

        if cost = distance doorway then
            let between = summaries[layout[r, c]].Between

            for other in 0..3 do
                relax (pos, other) (cost + between[side, other])

            let neighbour = Grid.add pos Grid.directions4[side]

            if Grid.inBounds layout neighbour then
                relax (neighbour, opposite side) (cost + 1L)

    distance

let deepen (rooms: Map<char, Room>) (summaries: Map<char, Summary>) =
    rooms
    |> Map.map (fun _ room ->
        let layout = room.Layout
        let size = Array2D.length1 layout
        let paths = shortestPaths layout summaries
        let outerDoor side = door size side, side

        let fromWall column entry =
            [
                for r in 0 .. size - 1 do
                    for side in 0..3 do
                        ((r, column), side), entry summaries[layout[r, column]] |> Array.item side
            ]

        let fromDoors = Array.init 4 (fun side -> paths [ outerDoor side, 0L ])
        let fromLeft = paths (fromWall 0 _.FromLeft)
        let fromRight = paths (fromWall (size - 1) _.FromRight)

        {
            Between = Array2D.init 4 4 (fun a b -> fromDoors[a](outerDoor b))
            FromLeft = Array.init 4 (outerDoor >> fromLeft)
            FromRight = Array.init 4 (outerDoor >> fromRight)
            Across =
                fromWall (size - 1) _.FromRight
                |> List.map (fun (doorway, exit) -> fromLeft doorway + exit)
                |> List.min
        })

let fewestSteps expansions (input: string) =
    let rooms = parse input
    let mundaneRooms = rooms |> Map.map (fun _ room -> mundane room)

    let deployed =
        [ 0..expansions ]
        |> List.fold (fun summaries _ -> deepen rooms summaries) mundaneRooms

    deployed['T'].Across

let part1 (input: string) = fewestSteps 8 input

let part2 (_input: string) : int64 = raise (NotImplementedException())
