module AdventOfCode.Tests.Day08Tests

open Xunit
open AdventOfCode.Days.Day08

let example =
    """
Seed: abcde
Password start: 60
Password length: 8
"""

[<Fact>]
let ``Part 1 example`` () = Assert.Equal("dceacbed", part1 example)

[<Fact>]
let ``Extension matches the worked steps`` () =
    Assert.Equal("abcdeacbedccaed", extend 15 "abcde")
    Assert.Equal("abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccdceacbedeacc", extend 70 "abcde")

[<Fact>]
let ``Tracing letters back agrees with extending`` () =
    let text = extend 5000 "abcde"

    for i in 0 .. text.Length - 1 do
        Assert.Equal(text[i], letterAt "abcde" (int64 i))

[<Fact>]
let ``Part 2 example`` () = Assert.Equal("edebcaac", part2 example)
