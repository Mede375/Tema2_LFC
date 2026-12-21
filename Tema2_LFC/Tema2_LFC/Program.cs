using Antlr4.Runtime;

const string InputFile = "input.txt";

if (!File.Exists(InputFile))
{
    Console.WriteLine($"Nu găsesc fișierul {InputFile}.");
    return;
}

string source = File.ReadAllText(InputFile);
Console.WriteLine("=== Program sursă ===");
Console.WriteLine(source);

var lexer = new MiniLangLexer(new AntlrInputStream(source));
var tokens = new CommonTokenStream(lexer);
tokens.Fill();

Console.WriteLine("=== Tokeni ===");
foreach (IToken t in tokens.GetTokens())
{
    string name = lexer.Vocabulary.GetSymbolicName(t.Type);
    Console.WriteLine($"<{name}, {t.Text}, {t.Line}>");
}