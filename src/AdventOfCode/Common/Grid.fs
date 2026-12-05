/// A small 2D grid toolkit, since nearly every year has grid puzzles.
module AdventOfCode.Common.Grid

/// (row, column)
type Pos = int * int

let up: Pos = (-1, 0)
let down: Pos = (1, 0)
let left: Pos = (0, -1)
let right: Pos = (0, 1)

/// The four orthogonal directions.
let directions4 = [| up; right; down; left |]

/// The eight directions including diagonals.
let directions8 =
    [|
        for dr in -1 .. 1 do
            for dc in -1 .. 1 do
                if (dr, dc) <> (0, 0) then
                    yield (dr, dc)
    |]

let add ((r1, c1): Pos) ((r2, c2): Pos) : Pos = (r1 + r2, c1 + c2)

let manhattan ((r1, c1): Pos) ((r2, c2): Pos) = abs (r1 - r2) + abs (c1 - c2)

/// Parses the input into a 2D char array indexed [row, col].
let parse (input: string) =
    let lines = Input.lines input
    Array2D.init lines.Length lines[0].Length (fun r c -> lines[r][c])

let inBounds (grid: 'T[,]) ((r, c): Pos) =
    r >= 0 && c >= 0 && r < Array2D.length1 grid && c < Array2D.length2 grid

let tryGet (grid: 'T[,]) ((r, c) as pos: Pos) =
    if inBounds grid pos then Some grid[r, c] else None

/// All positions with their values, row by row.
let cells (grid: 'T[,]) =
    seq {
        for r in 0 .. Array2D.length1 grid - 1 do
            for c in 0 .. Array2D.length2 grid - 1 do
                yield (r, c), grid[r, c]
    }

/// Positions of every cell matching the predicate.
let findAll predicate (grid: 'T[,]) =
    cells grid |> Seq.filter (snd >> predicate) |> Seq.map fst

/// In-bounds orthogonal neighbours of a position.
let neighbours4 grid pos =
    directions4 |> Seq.map (add pos) |> Seq.filter (inBounds grid)

/// In-bounds neighbours of a position, including diagonals.
let neighbours8 grid pos =
    directions8 |> Seq.map (add pos) |> Seq.filter (inBounds grid)
