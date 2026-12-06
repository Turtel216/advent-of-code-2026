module AdventOfCode.Tests.Day03Tests

open Xunit
open AdventOfCode.Days.Day03

let part1Examples: obj[] list =
    [
        [| "#...#\n.....\n.....\n.....\n#...#"; 1L |]
        [| ".#..#\n.....\n.....\n.#..#\n....."; 1L |]
        [| ".....\n.....\n.##..\n.##..\n....."; 1L |]
        [| "#.###\n.##.#\n##.##\n.#.#.\n.##.#"; 1L |]
        [| "#..#\n.##.\n.##.\n#..#"; 2L |]
        [| "#...#\n.....\n..#.#\n.....\n#.#.#"; 2L |]
        [| "#...#..\n.......\n..#...#\n.......\n#...#..\n.......\n..#...#"; 2L |]
        [| ".##..\n.##.#\n.....\n#.##.\n..##."; 2L |]
        [| "#.#.#\n.....\n#.#.#\n.....\n#.#.#"; 5L |]
        [| "#####\n#####\n#####\n#####\n#####"; 30L |]
    ]

[<Theory; MemberData(nameof part1Examples)>]
let ``Part 1 examples`` (map: string, expected: int64) = Assert.Equal(expected, part1 map)

let part2Examples: obj[] list =
    [
        [| "#...#\n.....\n.....\n.....\n#...#"; 1L |]
        [| ".#...\n....#\n.....\n#....\n...#."; 1L |]
        [| "..#..\n.....\n#...#\n.....\n..#.."; 1L |]
        [| "....#..\n.......\n#......\n.......\n......#\n.......\n..#...."; 1L |]
        [| "#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#"; 6L |]
        [| "..#....\n....#..\n.#....#\n...#...\n#....#.\n..#....\n....#.."; 6L |]
        [| "#.###\n.##.#\n##.##\n.#.#.\n.##.#"; 5L |]
        [| "#######\n#######\n#######\n#######\n#######\n#######\n#######"; 196L |]
    ]

[<Theory; MemberData(nameof part2Examples)>]
let ``Part 2 examples`` (map: string, expected: int64) = Assert.Equal(expected, part2 map)
