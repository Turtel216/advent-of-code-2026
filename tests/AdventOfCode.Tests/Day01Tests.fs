module AdventOfCode.Tests.Day01Tests

open Xunit
open AdventOfCode.Days.Day01

let example =
    """
57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76
"""

[<Fact>]
let ``Part 1 example`` () = Assert.Equal(186276L, part1 example)

[<Fact>]
let ``Part 2 example`` () = Assert.Equal(193050L, part2 example)
