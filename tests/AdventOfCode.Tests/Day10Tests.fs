module AdventOfCode.Tests.Day10Tests

open Xunit
open AdventOfCode.Days.Day10

let example =
    """
###################
#@#...#@....#@....#
#.#.#.#.###.#.#####
#...#.#.#.#.#.#...#
#.#####.#.#.#.#.#.#
#....S#...#S#...#S#
###################

#########################
#@..#.#@....#@..#.#@....#
#.###.#.#####.#.#.#####.#
#.....#.#...#.#.#.#.#...#
#####.#.#.###.###.#.#.###
#....S#....S#....S#....S#
#########################

#########################
#@..#...#@....#.#@......#
#.#.#.#.#.#####.#.#.#####
#.#...#.#.#.....#.#.....#
#.#######.#.###.#.#####.#
#...#...#.#...#.#.#...#.#
#.#.#.###.###.#.#.###.#.#
#.#....S#.....#S#...#..S#
#########################
"""

[<Fact>]
let ``Fewest instructions per region`` () =
    Assert.Equal<int[]>([| 28; 36; 48 |], parse example |> Array.map fewestInstructions)

[<Fact>]
let ``Part 1 example`` () = Assert.Equal(48384L, part1 example)

[<Fact>]
let ``Fewest broadcasts per region`` () =
    Assert.Equal<int[]>([| 21; 16; 34 |], parse example |> Array.map fewestBroadcasts)

[<Fact>]
let ``Part 2 example`` () = Assert.Equal(11424L, part2 example)
