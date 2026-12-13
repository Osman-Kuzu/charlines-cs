using System.Text;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: dotnet run --project charlines-cs.csproj -c Release -- <file>");
    return 2;
}

try
{
    using var reader = new StreamReader(
        args[0],
        new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true),
        detectEncodingFromByteOrderMarks: true);

    var lineNumber = 1;
    string? line;
    while ((line = reader.ReadLine()) is not null)
    {
        Console.WriteLine($"{lineNumber} {CharLines.CountCharacters(line)}");
        lineNumber++;
    }

    return 0;
}
catch (Exception ex) when (ex is ArgumentException
                         or DecoderFallbackException
                         or IOException
                         or NotSupportedException
                         or UnauthorizedAccessException)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    return 1;
}
