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

const string TokensFile = "tokens.txt";
TokenListWriter.Write(tokens.GetTokens(), lexer.Vocabulary, TokensFile);
Console.WriteLine($"Lista de tokeni: {TokensFile}");

errors.WriteToFile(ErrorsFile);
Console.WriteLine(errors.HasErrors
    ? $"{errors.Count} erori. Vezi {ErrorsFile}."
    : "Nicio eroare.");

var parser = new MiniLangParser(tokens);
var tree = parser.program();

Console.WriteLine("=== Arbore sintactic ===");
Console.WriteLine(tree.ToStringTree(parser));
Console.WriteLine($"Erori sintactice: {parser.NumberOfSyntaxErrors}");