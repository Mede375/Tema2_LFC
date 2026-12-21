using Antlr4.Runtime;
using Tema2_LFC;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Mod test: rulează toate fișierele din tests/
if (args.Length > 0 && args[0] == "--tests")
{
    RunTests("tests");
    return;
}

// Mod normal: input.txt sau fișierul dat ca argument
string inputFile = args.Length > 0 ? args[0] : "input.txt";

if (!File.Exists(inputFile))
{
    Console.WriteLine($"Nu găsesc fișierul {inputFile}.");
    return;
}

var errors = Compile(File.ReadAllText(inputFile), "tokens.txt");
errors.WriteToFile("errors.txt");

Console.WriteLine("Lista de tokeni: tokens.txt");
Console.WriteLine(errors.HasErrors
    ? $"{errors.Count} erori. Vezi errors.txt."
    : "Nicio eroare.");


static ErrorList Compile(string source, string? tokensFile)
{
    var errors = new ErrorList();

    // 1. Analiza lexicală
    var lexer = new MiniLangLexer(new AntlrInputStream(source));
    lexer.RemoveErrorListeners();
    var tokens = new CommonTokenStream(lexer);
    tokens.Fill();

    LexicalChecker.Check(tokens.GetTokens(), errors);
    if (tokensFile != null)
        TokenListWriter.Write(tokens.GetTokens(), lexer.Vocabulary, tokensFile);

    // 2. Analiza sintactică
    var parser = new MiniLangParser(tokens);
    parser.RemoveErrorListeners();
    parser.AddErrorListener(new SyntaxErrorListener(errors));
    var tree = parser.program();

    // 3. Analiza semantică: etapa 2 (Persoana 2)
    // Rulează doar dacă parser.NumberOfSyntaxErrors == 0.
    // Primește `tree` și adaugă erorile în aceeași listă `errors`.

    return errors;
}

static void RunTests(string folder)
{
    if (!Directory.Exists(folder))
    {
        Console.WriteLine($"Nu găsesc folderul {folder}.");
        return;
    }

    foreach (string file in Directory.GetFiles(folder, "*.txt").OrderBy(f => f))
    {
        string source = File.ReadAllText(file);
        string expected = source.Split('\n')[0].Trim();

        Console.WriteLine($"=== {Path.GetFileName(file)}");
        if (expected.StartsWith("//"))
            Console.WriteLine($"    {expected}");

        var errors = Compile(source, null);
        foreach (var e in errors.All)
            Console.WriteLine($"    {e}");
        if (!errors.HasErrors)
            Console.WriteLine("    Nicio eroare.");
        Console.WriteLine();
    }
}