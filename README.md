# charlines-cs
Count the characters on each line of one local text file.
## What it does
This .NET 8 console program reads exactly one local file with StreamReader.ReadLine semantics and prints one 1-based line number and Unicode scalar value count per line, such as `1 5`; blank lines print a count of 0, whitespace is counted, newline characters are excluded, CRLF is one line break, and a final line without a newline is counted. An empty file prints nothing and exits 0. Wrong argument counts print usage and exit 2, while missing, unreadable, invalid, or unsupported input files print an error and exit 1.
## Quick start
```
dotnet build charlines-cs.csproj -c Release
```
```
dotnet run --project charlines-cs.csproj -c Release -- sample.txt
```
```
1 5
2 0
3 6
4 6
```
Each output line reports the input line number followed by its Unicode scalar value count.
## Tests
```
dotnet run --project tests/tests.csproj -c Release
```
.NET 8 base class library only, with no NuGet packages.
## Roadmap
Further work is tracked in [ROADMAP.md](ROADMAP.md), including optional JSON output.
