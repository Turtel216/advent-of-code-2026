# Advent of Code 2026 in F#

[![CI](https://github.com/Turtel216/advent-of-code-2026/actions/workflows/ci.yml/badge.svg)](https://github.com/Turtel216/advent-of-code-2026/actions/workflows/ci.yml)

My solutions to [Advent of Code 2026](https://adventofcode.com/2026), written in F# on .NET 10.

## Progress

| Day | Puzzle | Part 1 | Part 2 | Solution |
| --: | ------ | :----: | :----: | -------- |
| 1   | [Day 1](https://adventofcode.com/2026/day/1) | ⭐ | ⭐ | [Day01.fs](src/AdventOfCode/Days/Day01.fs) |
| 2   | [Day 2](https://adventofcode.com/2026/day/2) | ⭐ | ⭐ | [Day02.fs](src/AdventOfCode/Days/Day02.fs) |
| 3   | [Day 3](https://adventofcode.com/2026/day/3) | ⭐ | ⭐ | [Day03.fs](src/AdventOfCode/Days/Day03.fs) |
| 4   | [Day 4](https://adventofcode.com/2026/day/4) | ⭐ | ⭐ | [Day04.fs](src/AdventOfCode/Days/Day04.fs) |
| 5   | [Day 5](https://adventofcode.com/2026/day/5) | ⭐ | ⭐ | [Day05.fs](src/AdventOfCode/Days/Day05.fs) |
| 6   | [Day 6](https://adventofcode.com/2026/day/6) | ⭐ | ⭐ | [Day06.fs](src/AdventOfCode/Days/Day06.fs) |
| 7   | [Day 7](https://adventofcode.com/2026/day/7) | ⭐ | ⭐ | [Day07.fs](src/AdventOfCode/Days/Day07.fs) |
| 8   | [Day 8](https://adventofcode.com/2026/day/8) | ⭐ | ⭐ | [Day08.fs](src/AdventOfCode/Days/Day08.fs) |
| 9   | [Day 9](https://adventofcode.com/2026/day/9) | ⭐ | ⭐ | [Day09.fs](src/AdventOfCode/Days/Day09.fs) |
| 10  | [Day 10](https://adventofcode.com/2026/day/10) | ⭐ | ⭐ | [Day10.fs](src/AdventOfCode/Days/Day10.fs) |
| 11  | [Day 11](https://adventofcode.com/2026/day/11) | ⭐ | ⭐ | [Day11.fs](src/AdventOfCode/Days/Day11.fs) |
| 12  | [Day 12](https://adventofcode.com/2026/day/12) | ⭐ | :) | [Day12.fs](src/AdventOfCode/Days/Day12.fs) |

## Project layout

```
src/AdventOfCode/
  Common/          Shared helpers (input parsing, 2D grids)
  Days/DayNN.fs    One module per day, exposing part1 and part2
  Runner.fs        Finds day modules and runs them against inputs
  Program.fs       Command-line entry point
tests/AdventOfCode.Tests/
  DayNNTests.fs    Tests against the examples from each puzzle description
scripts/new-day.fsx  Scaffolds a new day
inputs/            Your puzzle inputs (not committed)
```

## Usage

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```sh
dotnet fsi scripts/new-day.fsx 2         # scaffold day 2 (solution, tests, project entries)
dotnet run --project src/AdventOfCode -- 2      # run both parts of day 2
dotnet run --project src/AdventOfCode -- 2 1    # run only part 1
dotnet run --project src/AdventOfCode -- all    # run every implemented day
dotnet run --project src/AdventOfCode -c Release -- all   # same, with optimisations for fair timings

dotnet test                              # run the example tests
dotnet fantomas .                        # format the code
```

### Puzzle inputs

Inputs go in `inputs/dayNN.txt` and are git-ignored: the Advent of Code author
[asks that inputs not be shared publicly](https://adventofcode.com/2026/about).
That is also why the tests only use the examples from the puzzle descriptions.

### Workflow for a new day

1. `dotnet fsi scripts/new-day.fsx <day>` and save your input to `inputs/dayNN.txt`.
2. Paste the puzzle's example into `tests/AdventOfCode.Tests/DayNNTests.fs`, fill in the expected answer and remove `Skip`.
3. Implement `part1` in `src/AdventOfCode/Days/DayNN.fs` until `dotnet test` passes, then run it on your input.
4. Repeat for part 2. Change the `int64` return type if a puzzle needs something else (any type works, the runner prints it).

## Continuous integration

Every push and pull request runs [`.github/workflows/ci.yml`](.github/workflows/ci.yml), which

- checks formatting with Fantomas (`dotnet fantomas --check .`),
- builds in Release mode with warnings treated as errors,
- runs the test suite.

Locally, warnings stay warnings so you can hack freely; set `CI=true` to reproduce the strict CI build.
Dependabot keeps the actions and NuGet packages up to date.
