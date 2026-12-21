using Antlr4.Runtime;
using Tema2_LFC;

Console.OutputEncoding = System.Text.Encoding.UTF8;

const string InputFile = "input.txt";
const string TokensFile = "tokens.txt";
const string ErrorsFile = "errors.txt";

if (!File.Exists(InputFile))
{
    Console.WriteLine($"Nu găsesc fișierul {InputFile}.");
    return;
}

string source = File.ReadAllText(InputFile);
var errors = new ErrorList();

// 1. Analiza lexicală
var lexer = new MiniLangLexer(new AntlrInputStream(source));
lexer.RemoveErrorListeners();
var tokens = new CommonTokenStream(lexer);
tokens.Fill();

LexicalChecker.Check(tokens.GetTokens(), errors);
TokenListWriter.Write(tokens.GetTokens(), lexer.Vocabulary, TokensFile);

// 2. Analiza sintactică
var parser = new MiniLangParser(tokens);
parser.RemoveErrorListeners();
parser.AddErrorListener(new SyntaxErrorListener(errors));
var tree = parser.program();

// 3. Analiza semantică: etapa 2 (Persoana 2)
// Rulează doar dacă parser.NumberOfSyntaxErrors == 0.
// Primește `tree` și adaugă erorile în aceeași listă `errors`.

// 4. Rezultate
errors.WriteToFile(ErrorsFile);
Console.WriteLine($"Lista de tokeni: {TokensFile}");
Console.WriteLine(errors.HasErrors
    ? $"{errors.Count} erori. Vezi {ErrorsFile}."
    : "Nicio eroare.");