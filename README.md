# C# Practice Project

A small .NET console application for practicing C# fundamentals. The project
targets .NET 10 and uses the .NET SDK's implicit usings.

## Run the project

From the project directory, run:

```bash
dotnet run
```

The current entry point is `Practice.Main`. It runs the calculate-delegate
example, then creates a `Button`, subscribes to its `OnClick` event, and clicks
the button.

## Examples in the source

- `ConditionalStatement.cs`: voting eligibility, marks classification, and a
  day-of-week switch statement.
- `LoopsPractive.cs`: `for`, `while`, and `do-while` loop examples.
- `EmployeeDataType.cs`: examples of common C# value and reference types.
- `Animal.cs` and `Dog.cs`: an interface and its implementation.
- `DelegateExamle.cs`: delegates, including a delegate that calculates a sum.
- `Button.cs`: an event that is raised when the button is clicked.
- `LambadaExample.cs`: a regular addition method and lambda expressions.
- `AsynchronousProgrammingEx.cs`: a synchronous example using `Thread.Sleep`.

`DoubtQuestion.cs` and `Test.cs` currently contain commented-out code. Several
other examples are also present in `Practice.Main` as commented-out calls, so
they do not run unless enabled.