module AdventOfCode.Tests.CommonTests

open Xunit
open AdventOfCode.Common

[<Fact>]
let ``ints extracts negative and positive numbers`` () =
    Assert.Equal<int[]>([| 12; -3; 450 |], Input.ints "x=12, y=-3 -> 450")

[<Fact>]
let ``blocks splits on blank lines and handles CRLF`` () =
    let result = Input.blocks "a\r\nb\r\n\r\nc\r\n"
    Assert.Equal<string[][]>([| [| "a"; "b" |]; [| "c" |] |], result)

[<Fact>]
let ``grid neighbours stay in bounds`` () =
    let grid = Grid.parse "ab\ncd"
    Assert.Equal('d', grid[1, 1])
    Assert.Equal<Grid.Pos list>([ (0, 1); (1, 0) ], Grid.neighbours4 grid (0, 0) |> List.ofSeq)
    Assert.Equal(3, Grid.neighbours8 grid (1, 1) |> Seq.length)
