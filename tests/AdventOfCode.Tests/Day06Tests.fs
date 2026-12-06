module AdventOfCode.Tests.Day06Tests

open Xunit
open AdventOfCode.Days.Day06

let example =
    """
7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3
"""

[<Fact>]
let ``Part 1 example`` () = Assert.Equal(6L, part1 example)

[<Fact>]
let ``Oriented example`` () =
    let anchors = [ 1, (11, 20); 2, (10, 22); 3, (12, 20) ]
    Assert.Equal((12, 22), parse example |> layout |> locate anchors 7)
