using Antlr4.Runtime;
using Tema2_LFC;

Console.OutputEncoding = System.Text.Encoding.UTF8;

const string InputFile = "input.txt";
const string ErrorsFile = "errors.txt";

if (!File.Exists(InputFile))
{
    Console.WriteLine($"Nu găsesc fișierul {InputFile}.");
    return;
}

string source = File.ReadAllText(InputFile);

var lexer = new MiniLangLexer(new AntlrInputStream(source));
var tokens = new CommonTokenStream(lexer);
tokens.Fill();

var errors = new ErrorList();
LexicalChecker.Check(tokens.GetTokens(), errors);

Console.WriteLine("=== Tokeni ===");
foreach (IToken t in tokens.GetTokens())
{
    string name = lexer.Vocabulary.GetSymbolicName(t.Type);
    Console.WriteLine($"<{name}, {t.Text}, {t.Line}>");
}

errors.WriteToFile(ErrorsFile);
Console.WriteLine(errors.HasErrors
    ? $"{errors.Count} erori. Vezi {ErrorsFile}."
    : "Nicio eroare.");