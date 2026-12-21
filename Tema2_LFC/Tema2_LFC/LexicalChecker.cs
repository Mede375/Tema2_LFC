using Antlr4.Runtime;

namespace Tema2_LFC;

public static class LexicalChecker
{
    public static void Check(IList<IToken> tokens, ErrorList errors)
    {
        foreach (IToken t in tokens)
        {
            switch (t.Type)
            {
                case MiniLangLexer.ERROR_CHAR:
                    errors.Add(ErrorKind.Lexical, t.Line,
                        $"caracter nepermis '{t.Text}'");
                    break;

                case MiniLangLexer.UNCLOSED_STRING:
                    errors.Add(ErrorKind.Lexical, t.Line,
                        $"șir de caractere neînchis sau întins pe mai multe rânduri: {t.Text}");
                    break;

                case MiniLangLexer.UNCLOSED_COMMENT:
                    errors.Add(ErrorKind.Lexical, t.Line,
                        "comentariu bloc neînchis");
                    break;
            }
        }
    }
}