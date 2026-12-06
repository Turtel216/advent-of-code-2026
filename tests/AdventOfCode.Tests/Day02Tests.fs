module AdventOfCode.Tests.Day02Tests

open Xunit
open AdventOfCode.Days.Day02

[<Theory>]
[<InlineData("obbvb", 16L)>]
[<InlineData("roygbv", 11L)>]
[<InlineData("vbgyor", 30L)>]
[<InlineData("vvvvvv", 35L)>]
let ``Part 1 examples`` (program: string, expected: int64) = Assert.Equal(expected, part1 program)

[<Theory>]
[<InlineData("rybryb", 32L)>]
[<InlineData("vrvbvg", 33L)>]
[<InlineData("groovyyoyo", 55L)>]
[<InlineData("roygbvroygbvroygbv", 103L)>]
let ``Part 2 examples`` (program: string, expected: int64) = Assert.Equal(expected, part2 program)

[<Fact>]
let ``Rearranges to the furthest colour first`` () =
    let rearranged = "rybryb" |> parse |> rearrange |> Array.map (fun c -> colours[c])
    Assert.Equal("rrbbyy", System.String rearranged)
