using System.Text;

var tests = new (string Name, Action Test)[]
{
    ("basic counts", BasicCounts),
    ("blank line", BlankLineCountsZero),
    ("whitespace counts", WhitespaceCounts),
    ("single character", SingleCharacterCounts),
    ("empty file", EmptyFileProducesNoLines),
    ("final line without newline", FinalLineWithoutNewlineIsCounted),
    ("astral plane character", AstralPlaneCharacterCountsAsOneScalar),
    ("CRLF", CrLfSeparatesLines),
};

var failures = new List<string>();
foreach (var (name, test) in tests)
{
    try
    {
        test();
        Console.WriteLine($"PASS {name}");
    }
    catch (Exception ex)
    {
        failures.Add($"FAIL {name}: {ex.Message}");
    }
}

foreach (var failure in failures)
{
    Console.Error.WriteLine(failure);
}

Console.WriteLine($"{tests.Length - failures.Count}/{tests.Length} tests passed");
return failures.Count == 0 ? 0 : 1;

static void BasicCounts()
{
    AssertEqual(5, CharLines.CountCharacters("hello"));
    AssertEqual(6, CharLines.CountCharacters("world!"));
}

static void BlankLineCountsZero()
{
    AssertEqual(0, CharLines.CountCharacters(string.Empty));
}

static void WhitespaceCounts()
{
    AssertEqual(6, CharLines.CountCharacters("  hi  "));
}

static void SingleCharacterCounts()
{
    AssertEqual(1, CharLines.CountCharacters("x"));
}

static void EmptyFileProducesNoLines()
{
    var path = CreateFile(string.Empty);
    try
    {
        using var reader = new StreamReader(path, new UTF8Encoding(false, true));
        AssertEqual(0, ReadLines(reader).Count);
    }
    finally
    {
        File.Delete(path);
    }
}

static void FinalLineWithoutNewlineIsCounted()
{
    var path = CreateFile("one\ntwo");
    try
    {
        using var reader = new StreamReader(path, new UTF8Encoding(false, true));
        var lines = ReadLines(reader);
        AssertSequenceEqual(new[] { 3, 3 }, lines);
    }
    finally
    {
        File.Delete(path);
    }
}

static void AstralPlaneCharacterCountsAsOneScalar()
{
    AssertEqual(1, CharLines.CountCharacters("😀"));
    AssertEqual(3, CharLines.CountCharacters("A😀B"));
}

static void CrLfSeparatesLines()
{
    var path = CreateFile("a\r\r\nbb\r\n");
    try
    {
        using var reader = new StreamReader(path, new UTF8Encoding(false, true));
        var lines = ReadLines(reader);
        AssertSequenceEqual(new[] { 1, 0, 2 }, lines);
    }
    finally
    {
        File.Delete(path);
    }
}

static string CreateFile(string content)
{
    var path = Path.Combine(Path.GetTempPath(), $"charlines-test-{Guid.NewGuid():N}.txt");
    File.WriteAllText(path, content, new UTF8Encoding(false));
    return path;
}

static List<int> ReadLines(TextReader reader)
{
    var counts = new List<int>();
    string? line;
    while ((line = reader.ReadLine()) is not null)
    {
        counts.Add(CharLines.CountCharacters(line));
    }

    return counts;
}

static void AssertEqual<T>(T expected, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException($"expected {expected}, got {actual}");
    }
}

static void AssertSequenceEqual(IReadOnlyList<int> expected, IReadOnlyList<int> actual)
{
    AssertEqual(expected.Count, actual.Count);
    for (var index = 0; index < expected.Count; index++)
    {
        AssertEqual(expected[index], actual[index]);
    }
}
