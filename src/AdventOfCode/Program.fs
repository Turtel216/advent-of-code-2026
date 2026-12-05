module AdventOfCode.Program

open System
open AdventOfCode.Runner

let private formatElapsed (t: TimeSpan) =
    if t.TotalSeconds >= 1.0 then
        $"%.2f{t.TotalSeconds} s"
    elif t.TotalMilliseconds >= 1.0 then
        $"%.1f{t.TotalMilliseconds} ms"
    else
        $"%.0f{t.TotalMicroseconds} µs"

/// Runs both parts of a day (or only one) and prints the results. Returns false on failure.
let private runDay day (parts: int list) =
    match tryReadInput day with
    | None ->
        eprintfn $"Day %02d{day}: missing input file {inputPath day}"
        false
    | Some input ->
        parts
        |> List.map (fun part ->
            match runPart day part input with
            | Solved(answer, elapsed) ->
                printfn $"Day %02d{day} part {part}: %-20s{answer} (%s{formatElapsed elapsed})"
                true
            | NotImplemented ->
                printfn $"Day %02d{day} part {part}: not implemented yet"
                true
            | Failed e ->
                eprintfn $"Day %02d{day} part {part}: FAILED - {e.Message}"
                false)
        |> List.forall id

let private usage () =
    printfn
        """Usage:
  dotnet run --project src/AdventOfCode -- <day> [part]   Run a single day (optionally a single part)
  dotnet run --project src/AdventOfCode -- all            Run every implemented day
  dotnet run --project src/AdventOfCode                   Run the latest implemented day"""

[<EntryPoint>]
let main argv =
    let ok =
        match argv with
        | [||] ->
            match availableDays () |> Array.tryLast with
            | Some day -> runDay day [ 1; 2 ]
            | None ->
                printfn "No days implemented yet. Create one with: dotnet fsi scripts/new-day.fsx 1"
                true
        | [| "all" |] ->
            availableDays ()
            |> Array.map (fun day -> runDay day [ 1; 2 ])
            |> Array.forall id
        | [| day |] when fst (Int32.TryParse day) -> runDay (int day) [ 1; 2 ]
        | [| day; part |] when fst (Int32.TryParse day) && (part = "1" || part = "2") -> runDay (int day) [ int part ]
        | _ ->
            usage ()
            false

    if ok then 0 else 1
