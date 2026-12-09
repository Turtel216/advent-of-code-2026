module AdventOfCode.Tests.Day09Tests

open Xunit
open AdventOfCode.Days.Day09

let example =
    """
...#..
......
F...F.
L..7..
......
...#..
"""

let tiny =
    """
F-7
|#|
L-J
"""

let larger =
    """
..........
.|.F..|...
..|....-..
...L.F-..J
L...#...-.
.....-...|
..7#L..|..
|.........
..||..-.-.
..........
"""

[<Fact>]
let ``Part 1 example`` () = Assert.Equal(290521L, part1 example)

[<Fact>]
let ``Part 1 tiny example`` () = Assert.Equal(50104L, part1 tiny)

[<Fact>]
let ``Part 1 larger example`` () = Assert.Equal(1853455L, part1 larger)

[<Fact>]
let ``Part 2 example`` () = Assert.Equal(662985L, part2 example)

[<Fact>]
let ``Part 2 tiny example is already a loop`` () = Assert.Equal(50104L, part2 tiny)

[<Fact>]
let ``Part 2 larger example`` () = Assert.Equal(2663193L, part2 larger)
