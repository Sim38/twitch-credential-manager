using System.CommandLine;

record AppCommand(
    string CommandName, 
    string Description, 
    Func<ParseResult, Task<int>> Action
);