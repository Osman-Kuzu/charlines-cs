using System.Text;

public static class CharLines
{
    public static int CountCharacters(string line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return line.EnumerateRunes().Count();
    }
}
