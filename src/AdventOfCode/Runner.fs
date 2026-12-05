/// Discovers solution modules (AdventOfCode.Days.DayNN) and runs them against puzzle inputs.
module AdventOfCode.Runner

open System
open System.Diagnostics
open System.IO
open System.Reflection

type Outcome =
    | Solved of answer: string * elapsed: TimeSpan
    | NotImplemented
    | Failed of exn

/// Finds the repository root by walking up until the solution file is found.
let repoRoot () =
    let rec search (dir: DirectoryInfo | null) =
        match dir with
        | null -> failwith "Could not locate the repository root (AdventOfCode.slnx)."
        | dir when File.Exists(Path.Combine(dir.FullName, "AdventOfCode.slnx")) -> dir.FullName
        | dir -> search dir.Parent

    search (DirectoryInfo(Directory.GetCurrentDirectory()))

let inputPath day =
    Path.Combine(repoRoot (), "inputs", $"day%02d{day}.txt")

let tryReadInput day =
    let path = inputPath day

    if File.Exists path then
        Some(File.ReadAllText path)
    else
        None

/// Days that have a solution module, in ascending order.
let availableDays () =
    Assembly.GetExecutingAssembly().GetTypes()
    |> Array.choose (fun t ->
        match t.Namespace, t.Name with
        | "AdventOfCode.Days", name when name.StartsWith "Day" ->
            match Int32.TryParse(name.Substring 3) with
            | true, n -> Some n
            | _ -> None
        | _ -> None)
    |> Array.sort

let private findPart day part =
    let typeName = $"AdventOfCode.Days.Day%02d{day}"

    match Assembly.GetExecutingAssembly().GetType typeName with
    | null -> failwith $"No solution module {typeName}. Create one with: dotnet fsi scripts/new-day.fsx {day}"
    | t ->
        match t.GetMethod($"part{part}", BindingFlags.Public ||| BindingFlags.Static) with
        | null -> failwith $"{typeName} has no public function part{part}."
        | m -> m

/// Runs one part of a day against the given input, timing it.
let runPart day part (input: string) =
    let method = findPart day part
    let sw = Stopwatch.StartNew()

    try
        let result = method.Invoke(null, [| box input |])
        sw.Stop()
        Solved(string result, sw.Elapsed)
    with :? TargetInvocationException as e ->
        match e.InnerException with
        | :? NotImplementedException -> NotImplemented
        | null -> Failed e
        | inner -> Failed inner
