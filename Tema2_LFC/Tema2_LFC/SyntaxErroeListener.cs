using Antlr4.Runtime;

namespace Tema2_LFC;

public class SyntaxErrorListener : BaseErrorListener
{
    private readonly ErrorList _errors;

    public SyntaxErrorListener(ErrorList errors)
    {
        _errors = errors;
    }

    public override void SyntaxError(TextWriter output, IRecognizer recognizer,
        IToken offendingSymbol, int line, int charPositionInLine,
        string msg, RecognitionException e)
    {
        _errors.Add(ErrorKind.Syntactic, line,
            $"{msg} (coloana {charPositionInLine + 1})");
    }
}