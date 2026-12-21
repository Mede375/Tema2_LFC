namespace Tema2_LFC;

public class ErrorList
{
    private readonly List<CompilerError> _errors = new();

    public int Count => _errors.Count;
    public bool HasErrors => _errors.Count > 0;

    public void Add(ErrorKind kind, int line, string message)
    {
        _errors.Add(new CompilerError(kind, line, message));
    }

    public void WriteToFile(string path)
    {
        var lines = _errors
            .OrderBy(e => e.Line)
            .Select(e => e.ToString())
            .ToList();

        if (lines.Count == 0)
            lines.Add("Nicio eroare.");

        File.WriteAllLines(path, lines);
    }
}