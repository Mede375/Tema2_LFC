using Antlr4.Runtime;

namespace Tema2_LFC;

public static class TokenListWriter
{
    public static void Write(IList<IToken> tokens, IVocabulary vocabulary, string path)
    {
        var lines = tokens
            .Where(t => t.Type != TokenConstants.EOF)
            .Where(t => t.Channel == TokenConstants.DefaultChannel)
            .Select(t => $"<{vocabulary.GetSymbolicName(t.Type)}, {t.Text}, {t.Line}>");

        File.WriteAllLines(path, lines);
    }
}