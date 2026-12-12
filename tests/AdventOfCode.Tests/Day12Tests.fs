module AdventOfCode.Tests.Day12Tests

open Xunit
open AdventOfCode.Days.Day12

let example =
    """
Room "T":

92tt9
2929t
TTt2T
ttt29
99t9t

##.##
##..#
..#..
#...#
##.##


Room "t":

t9tt9
9t2tt
t9t9t
tt22t
9tt29

##.##
##..#
..#..
#..##
##.##


Room "9":

92229
ttt9t
t2ttt
t9t29
9tt9t

##.##
###.#
..#..
#.###
##.##


Room "2":

92299
222t2
222t2
9t222
29229

##.##
#..##
..#..
##..#
##.##
"""

[<Fact>]
let ``Mundane deployment of the first map`` () =
    Assert.Equal(40L, fewestSteps 0 example)

[<Fact>]
let ``Part 1 example`` () = Assert.Equal(19472200L, part1 example)

[<Fact(Skip = "Not solved yet")>]
let ``Part 2 example`` () = Assert.Equal(0L, part2 example)
