module AdventOfCode.Tests.Day11Tests

open Xunit
open AdventOfCode.Common
open AdventOfCode.Days.Day11

let example =
    """
acc = acc + 48 if acc < 460
acc = 1538 - acc
acc = 2109 - acc if acc > 1055
acc = acc + 513
acc = acc + -8 if acc > 1554
acc = 3937 - acc
acc = 4773 - acc if acc > 2385
acc = acc + 1 if acc > 2380
acc = 4765 - acc if acc < 2382
acc = acc + -1 if acc < 2384
acc = 4769 - acc if acc < 2385
acc = acc + -359
"""

[<Fact>]
let ``Part 1 example`` () = Assert.Equal(3545L, part1 example)

[<Fact>]
let ``Locations producing pi`` () =
    let expected =
        """
        412, 415, 416, 421, 422, 423, 424, 429, 430, 433, 438, 441, 442, 447,
        448, 449, 450, 455, 456, 459, 460, 463, 464, 469, 470, 471, 472, 477,
        478, 481, 486, 489, 490, 495, 496, 497, 498, 503, 504, 507
        """
        |> Input.int64s
        |> List.ofArray

    let program = parse example

    let found =
        Array.foldBack preimage program [ pi, pi ]
        |> List.collect (fun (lo, hi) -> [ lo..hi ])

    Assert.Equal<int64 list>(expected, found)
    Assert.All(found, fun location -> Assert.Equal(pi, run program location))

[<Fact>]
let ``Part 2 example`` () = Assert.Equal(40L, part2 example)
