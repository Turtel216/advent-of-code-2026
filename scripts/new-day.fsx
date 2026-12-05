// Scaffolds a new day: solution module, test file, project entries and a README progress row.
//
// Usage:  dotnet fsi scripts/new-day.fsx <day>

open System
open System.IO

let year = 2026

let day =
    match fsi.CommandLineArgs |> Array.tail with
    | [| arg |] ->
        match Int32.TryParse arg with
        | true, d when d >= 1 && d <= 25 -> d
        | _ -> failwith $"Invalid day '{arg}', expected a number between 1 and 25."
    | _ -> failwith "Usage: dotnet fsi scripts/new-day.fsx <day>"

let root = Path.GetFullPath(Path.Combine(__SOURCE_DIRECTORY__, ".."))
let name = $"Day%02d{day}"
let marker = "<!-- new-day: insert above -->"

let writeIfMissing (path: string) (content: string) =
    if File.Exists path then
        printfn $"exists   {Path.GetRelativePath(root, path)}"
    else
        Directory.CreateDirectory(Path.GetDirectoryName path) |> ignore
        File.WriteAllText(path, content.TrimStart())
        printfn $"created  {Path.GetRelativePath(root, path)}"

/// Adds a <Compile> entry just above the marker comment, unless the project already has it.
let addCompile (projectPath: string) (includePath: string) =
    let text = File.ReadAllText projectPath
    let entry = $"<Compile Include=\"{includePath}\" />"

    if not (text.Contains entry) then
        let index = text.IndexOf marker

        if index < 0 then
            failwith $"Marker '{marker}' not found in {projectPath}"

        let lineStart = text.LastIndexOf('\n', index) + 1
        let indent = text.Substring(lineStart, index - lineStart)
        File.WriteAllText(projectPath, text.Insert(lineStart, $"{indent}{entry}\n"))
        printfn $"updated  {Path.GetRelativePath(root, projectPath)}"

let solution =
    $"""
module AdventOfCode.Days.{name}

// https://adventofcode.com/{year}/day/{day}

open System
open AdventOfCode.Common

let parse (input: string) = Input.lines input

let part1 (input: string) : int64 =
    let _lines = parse input
    raise (NotImplementedException())

let part2 (input: string) : int64 =
    let _lines = parse input
    raise (NotImplementedException())
"""

let tests =
    $"""
module AdventOfCode.Tests.{name}Tests

open Xunit
open AdventOfCode.Days.{name}

// Paste the example from https://adventofcode.com/{year}/day/{day} here.
let example =
    TQ
TQ

[<Fact(Skip = "Not solved yet")>]
let ``Part 1 example`` () = Assert.Equal(0L, part1 example)

[<Fact(Skip = "Not solved yet")>]
let ``Part 2 example`` () = Assert.Equal(0L, part2 example)
"""
    |> _.Replace("TQ", "\"\"\"")

writeIfMissing (Path.Combine(root, "src", "AdventOfCode", "Days", $"{name}.fs")) solution
writeIfMissing (Path.Combine(root, "tests", "AdventOfCode.Tests", $"{name}Tests.fs")) tests
addCompile (Path.Combine(root, "src", "AdventOfCode", "AdventOfCode.fsproj")) $"Days/{name}.fs"
addCompile (Path.Combine(root, "tests", "AdventOfCode.Tests", "AdventOfCode.Tests.fsproj")) $"{name}Tests.fs"

/// Adds a row for the day to the progress table in the README, keeping the table sorted.
let addReadmeRow () =
    let path = Path.Combine(root, "README.md")
    let lines = File.ReadAllLines path |> List.ofArray
    let link = $"[Day {day}](https://adventofcode.com/{year}/day/{day})"

    if not (lines |> List.exists _.Contains(link)) then
        let row =
            $"| %-3d{day} | {link} |   |   | [{name}.fs](src/AdventOfCode/Days/{name}.fs) |"

        let header = lines |> List.findIndex ((=) "## Progress")
        // Table rows follow the header line and the |---| separator line.
        let firstRow = (lines |> List.findIndex (fun l -> l.StartsWith "| --")) + 1

        let rows = lines |> List.skip firstRow |> List.takeWhile (fun l -> l.StartsWith "|")

        let dayOf (row: string) = int (row.Split('|').[1].Trim())

        let insertAt =
            firstRow + (rows |> List.takeWhile (fun r -> dayOf r < day) |> List.length)

        if firstRow > header then
            File.WriteAllLines(path, List.insertAt insertAt row lines)
            printfn "updated  README.md"

addReadmeRow ()

let inputFile = $"inputs/day%02d{day}.txt"

if not (File.Exists(Path.Combine(root, inputFile))) then
    printfn $"Save your puzzle input to {inputFile}"
