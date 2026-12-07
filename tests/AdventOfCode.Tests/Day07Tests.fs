module AdventOfCode.Tests.Day07Tests

open Xunit
open AdventOfCode.Days.Day07

let example =
    """
A is at 10606,13707
B is +17,-161 from A
C is -91,+60 from D
E is at 10379,13888
G is +0,-0 from H
SHOVEL is between F and C
F is at 9960,13817
D is between E and B
"""

[<Fact>]
let ``Part 1 example`` () =
    Assert.Equal("10185,13797", part1 example)

[<Fact>]
let ``Intermediate locations`` () =
    let locate = locator (Map.ofArray (parse example))
    Assert.Equal((10623, 13546), locate "B")
    Assert.Equal((10501, 13717), locate "D")
    Assert.Equal((10410, 13777), locate "C")

[<Fact>]
let ``Solver agrees with part 1`` () =
    let instructions = parse example
    Assert.Equal((10185, 13797), (solve fst instructions "SHOVEL", solve snd instructions "SHOVEL"))

[<Fact>]
let ``Part 2 works backwards from a midpoint`` () =
    let input =
        """
A is at 10,20
M is between A and X
M is +4,-6 from A
"""

    Assert.Equal("18,8", part2 input)
