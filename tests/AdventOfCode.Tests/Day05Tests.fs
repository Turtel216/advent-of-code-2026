module AdventOfCode.Tests.Day05Tests

open Xunit
open AdventOfCode.Common
open AdventOfCode.Days.Day05

let example = "[9] [*9] [/2] [1->9] [oct] [bksp]"

[<Theory>]
[<InlineData("0", "[3]", "3")>]
[<InlineData("3", "[3]", "33")>]
[<InlineData("0", "[*11]", "0")>]
[<InlineData("123", "[*11]", "1353")>]
[<InlineData("118", "[/7]", "16")>]
[<InlineData("16", "[/7]", "2")>]
[<InlineData("101", "[1->8]", "808")>]
[<InlineData("0", "[0->8]", "8")>]
[<InlineData("123", "[oct]", "173")>]
[<InlineData("173", "[oct]", "255")>]
[<InlineData("26", "[bksp]", "2")>]
[<InlineData("2", "[bksp]", "0")>]
[<InlineData("0", "[bksp]", "0")>]
let ``Button presses`` (display: string, button: string, expected: string) =
    Assert.Equal(bigint.Parse expected, press (bigint.Parse display) (parse button |> List.exactlyOne))

[<Fact>]
let ``Reachable in three presses`` () =
    let expected =
        Input.ints "0 1 2 4 5 8 9 11 13 36 40 49 81 89 99 119 121 143 729 819 891 999"
        |> Seq.map bigint
        |> Set.ofSeq

    Assert.Equal<Set<bigint>>(expected, parse example |> reachable 3)

[<Fact>]
let ``Part 1 example`` () = Assert.Equal(4268I, part1 example)

[<Fact>]
let ``Part 2 example`` () = Assert.Equal(35332647I, part2 example)
