module AdventOfCode.Days.Day10

// https://adventofcode.com/2026/day/10

open System
open System.Collections.Generic
open System.Numerics
open AdventOfCode.Common

let parse (input: string) =
    Input.blocks input |> Array.map (String.concat "\n" >> Grid.parse)

let distancesFrom (grid: char[,]) start =
    let distances = Dictionary<Grid.Pos, int>()
    distances[start] <- 0
    let queue = Queue [ start ]

    while queue.Count > 0 do
        let pos = queue.Dequeue()

        for (r, c) as next in Grid.neighbours4 grid pos do
            if grid[r, c] <> '#' && not (distances.ContainsKey next) then
                distances[next] <- distances[pos] + 1
                queue.Enqueue next

    distances

/// Robots are interchangeable, so whenever one blocks another they can trade destinations.
/// That makes the cheapest robot-to-shelter matching achievable despite collisions.
let fewestInstructions (grid: char[,]) =
    let robots = Grid.findAll ((=) '@') grid |> Array.ofSeq
    let shelters = Grid.findAll ((=) 'S') grid |> Array.ofSeq
    let distances = robots |> Array.map (distancesFrom grid)
    let assigned (used: int) = BitOperations.PopCount(uint used)
    let best = Array.create (1 <<< shelters.Length) Int32.MaxValue
    best[0] <- 0

    for used in 0 .. best.Length - 1 do
        let robot = assigned used

        if robot < robots.Length && best[used] < Int32.MaxValue then
            shelters
            |> Array.iteri (fun i shelter ->
                match distances[robot].TryGetValue shelter with
                | true, distance when used &&& (1 <<< i) = 0 ->
                    let next = used ||| (1 <<< i)
                    best[next] <- min best[next] (best[used] + distance)
                | _ -> ())

    best
    |> Seq.indexed
    |> Seq.filter (fun (used, _) -> assigned used = robots.Length)
    |> Seq.map snd
    |> Seq.min

let part1 (input: string) =
    parse input |> Array.map (fewestInstructions >> int64) |> Array.reduce (*)

/// A robot's reachable cells, numbered, with where each instruction takes it from each of them.
type Robot =
    {
        Start: int
        Moves: int[][]
        Sheltered: bool[]
    }

let robotAt (grid: char[,]) start =
    let cells = (distancesFrom grid start).Keys |> Array.ofSeq
    let index = cells |> Array.mapi (fun i pos -> pos, i) |> dict

    let step dir pos =
        match index.TryGetValue(Grid.add pos dir) with
        | true, next -> next
        | _ -> index[pos]

    {
        Start = index[start]
        Moves = Grid.directions4 |> Array.map (fun dir -> cells |> Array.map (step dir))
        Sheltered = cells |> Array.map (fun (r, c) -> grid[r, c] = 'S')
    }

/// Packs one cell per robot into a single number.
let encode (robots: Robot[]) (cells: int[]) =
    Array.fold2 (fun state robot cell -> state * int64 robot.Sheltered.Length + int64 cell) 0L robots cells

let decode (robots: Robot[]) (state: int64) =
    let cells = Array.zeroCreate robots.Length
    let mutable rest = state

    for i in robots.Length - 1 .. -1 .. 0 do
        let size = int64 robots[i].Sheltered.Length
        cells[i] <- int (rest % size)
        rest <- rest / size

    cells

let broadcast (robots: Robot[]) dir (cells: int[]) =
    Array.map2 (fun robot cell -> robot.Moves[dir][cell]) robots cells

let allSheltered (robots: Robot[]) (cells: int[]) =
    Array.forall2 (fun robot cell -> robot.Sheltered[cell]) robots cells

/// Exact instructions needed from every state of a small group, searching backwards from the goal.
/// States that can never get everyone sheltered stay at -1.
let stepsToShelter (robots: Robot[]) =
    let count =
        robots |> Array.fold (fun count robot -> count * robot.Sheltered.Length) 1

    let next =
        Array.init (4 * count) (fun i ->
            decode robots (int64 (i / 4))
            |> broadcast robots (i % 4)
            |> encode robots
            |> int)

    let firstPredecessor = Array.zeroCreate (count + 1)

    for target in next do
        firstPredecessor[target + 1] <- firstPredecessor[target + 1] + 1

    for state in 1..count do
        firstPredecessor[state] <- firstPredecessor[state] + firstPredecessor[state - 1]

    let predecessors = Array.zeroCreate next.Length
    let filled = Array.copy firstPredecessor

    next
    |> Array.iteri (fun i target ->
        predecessors[filled[target]] <- i / 4
        filled[target] <- filled[target] + 1)

    let steps = Array.create count -1
    let queue = Queue()

    for state in 0 .. count - 1 do
        if allSheltered robots (decode robots state) then
            steps[state] <- 0
            queue.Enqueue state

    while queue.Count > 0 do
        let state = queue.Dequeue()

        for previous in predecessors[firstPredecessor[state] .. firstPredecessor[state + 1] - 1] do
            if steps[previous] < 0 then
                steps[previous] <- steps[state] + 1
                queue.Enqueue previous

    steps

let rec combinations k items =
    match k, items with
    | 0, _ -> [ [] ]
    | _, [] -> []
    | k, item :: rest ->
        (combinations (k - 1) rest |> List.map (fun c -> item :: c))
        @ combinations k rest

/// A lower bound from the hardest pair of robots, or None when some pair is stuck for good.
let pairwiseEstimate (robots: Robot[]) =
    let tables =
        combinations (min 2 robots.Length) [ 0 .. robots.Length - 1 ]
        |> List.map (fun group ->
            let members = group |> List.map (fun i -> robots[i]) |> Array.ofList
            Array.ofList group, members, stepsToShelter members)

    fun (cells: int[]) ->
        let estimates =
            tables
            |> List.map (fun (group, members, steps) ->
                steps[group |> Array.map (fun i -> cells[i]) |> encode members |> int])

        if List.contains -1 estimates then
            None
        else
            Some(List.max estimates)

/// Every robot in the input is walled off on its own, so they never get in each other's way.
let fewestBroadcasts (grid: char[,]) =
    let robots = Grid.findAll ((=) '@') grid |> Seq.map (robotAt grid) |> Array.ofSeq
    let estimate = pairwiseEstimate robots
    let start = robots |> Array.map _.Start
    let best = Dictionary [ KeyValuePair(encode robots start, 0) ]
    let frontier = PriorityQueue<int[] * int, int>()
    estimate start |> Option.iter (fun guess -> frontier.Enqueue((start, 0), guess))

    let rec search () =
        match frontier.TryDequeue() with
        | false, _, _ -> failwith "The robots can never all be sheltered"
        | true, (cells, steps), _ when allSheltered robots cells -> steps
        | true, (cells, steps), _ ->
            if steps = best[encode robots cells] then
                for dir in 0..3 do
                    let next = broadcast robots dir cells
                    let state = encode robots next

                    let known =
                        match best.TryGetValue state with
                        | true, known -> known
                        | _ -> Int32.MaxValue

                    if steps + 1 < known then
                        estimate next
                        |> Option.iter (fun guess ->
                            best[state] <- steps + 1
                            frontier.Enqueue((next, steps + 1), steps + 1 + guess))

            search ()

    search ()

let part2 (input: string) =
    parse input |> Array.map (fewestBroadcasts >> int64) |> Array.reduce (*)
