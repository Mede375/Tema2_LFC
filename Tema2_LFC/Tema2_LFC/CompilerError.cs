namespace Tema2_LFC;

public enum ErrorKind
{
    Lexical,
    Syntactic,
    Semantic
}

public record CompilerError(ErrorKind Kind, int Line, string Message)
{
    public override string ToString()
    {
        string kind = Kind switch
        {
            ErrorKind.Lexical => "Eroare lexicală",
            ErrorKind.Syntactic => "Eroare sintactică",
            _ => "Eroare semantică"
        };
        return $"[{kind}] linia {Line}: {Message}";
    }
}