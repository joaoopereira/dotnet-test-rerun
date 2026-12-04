module Tests

open Xunit

// F# allows spaces in method names, so the FullyQualifiedName contains spaces (issue #435).
[<Fact>]
let ``always fails here`` () = Assert.True(false, "boom")
