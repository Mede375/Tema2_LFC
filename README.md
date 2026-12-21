# Tema 2 LFC: compilator ANTLR pentru un mini-limbaj

Compilator scris în C# cu ANTLR 4 pentru un mini-limbaj asemănător cu C. Citește programul sursă dintr-un fișier text, face analiza lexicală, sintactică și semantică și scrie rezultatele în fișiere text.

## Cerințe

- Visual Studio 2022 sau mai nou, cu **.NET desktop development**
- Java JDK 17 sau mai nou (`java -version` trebuie să meargă în cmd)
- Pachetele NuGet `Antlr4.Runtime.Standard` 4.13.1 și `Antlr4BuildTasks` 13.0.0 (se instalează singure la primul build)

## Cum se rulează

1. Deschide `Tema2_LFC/Tema2_LFC.slnx` în Visual Studio.
2. **Build → Rebuild Solution**, apoi Ctrl+F5.
3. Programul citește `input.txt` și scrie rezultatele lângă executabil, în `bin\Debug\net10.0\`.

Toate testele se rulează din terminal (**View → Terminal**), din folderul proiectului:

```
cd Tema2_LFC
dotnet run -- --tests
```

Pentru un singur fișier: `dotnet run -- tests\06_sint_punct_virgula.txt`.

## Fișiere generate

| Fișier | Conținut |
|---|---|
| `tokens.txt` | Lista de unități lexicale, câte una pe rând: `<token, lexemă, linie>` |
| `errors.txt` | Erorile lexicale, sintactice și semantice, ordonate după linie, sau `Nicio eroare.` |
| `globals.txt` | Variabilele globale (etapa 2) |
| `functions.txt` | Funcțiile, cu detaliile lor (etapa 2) |

## Structura proiectului

| Fișier | Rol |
|---|---|
| `MiniLang.g4` | Gramatica: regulile de parser sus, regulile de lexer jos |
| `Program.cs` | Pașii compilării, în ordine: lexer, parser, analiză semantică, rezultate |
| `CompilerError.cs` | O eroare: tip (`Lexical`, `Syntactic`, `Semantic`), linie, mesaj |
| `ErrorList.cs` | Lista comună de erori, scrisă în `errors.txt` |
| `LexicalChecker.cs` | Transformă tokenii de eroare în erori lexicale |
| `TokenListWriter.cs` | Scrie `tokens.txt` |
| `SyntaxErrorListener.cs` | Prinde erorile sintactice de la ANTLR |
| `tests/` | Programe de test; prima linie a fiecăruia spune ce rezultat se așteaptă |

Lexerul, parserul și clasa `MiniLangBaseVisitor` sunt generate automat de `Antlr4BuildTasks` la fiecare build, în `obj\Debug\`. Nu apar în proiect și nu se modifică de mână.

## Gramatica, pe scurt

- `program`: variabile globale (`varDecl SEMI`) și funcții (`functionDecl`), în orice ordine
- `varDecl`: `const`? tip nume (`=` expresie)?
- `functionDecl`: `returnType` nume `(` `paramList`? `)` `block`; `void` e permis doar ca tip returnat
- `statement`, cu etichetele: `VarDeclStmt`, `AssignStmt`, `ExprStmt`, `IfStmt`, `WhileStmt`, `ForStmt`, `ReturnStmt`, `BlockStmt`, `EmptyStmt`
- `assignment`: `ID op expr`, cu `op` una dintre `= += -= *= /= %=`; atribuirea e instrucțiune, nu expresie
- `expr`, cu etichetele, de la prioritatea cea mai mare: `ParenExpr`, `CallExpr`, `PostfixExpr`, `PrefixExpr`, `UnaryExpr`, `MulExpr`, `AddExpr`, `RelExpr`, `EqExpr`, `AndExpr`, `OrExpr`, `IntExpr`, `RealExpr`, `StringExpr`, `IdExpr`

Fiecare etichetă are în Visitor metoda ei, de exemplu `VisitIfStmt` sau `VisitCallExpr`. Linia unui nod se ia din `context.Start.Line`.

## Pentru etapa 2

- **Unde se conectează analiza semantică:** în `Program.cs`, la pasul 3 din metoda `Compile`. Rulează doar dacă `parser.NumberOfSyntaxErrors == 0` și primește arborele din variabila `tree`.
- **Cum se adaugă o eroare:** `errors.Add(ErrorKind.Semantic, linie, "mesaj");`. Apare automat în `errors.txt`, la locul ei după linie.
- **Visitorul propriu** extinde `MiniLangBaseVisitor<T>`, dar nu poate avea numele `MiniLangVisitor`, pentru că acesta e folosit de ANTLR. Clasele proprii stau în namespace-ul `Tema2_LFC`; cele generate n-au namespace și se folosesc direct.
- **Nu genera cod din VS Code.** Dacă extensia ANTLR creează fișiere `MiniLang*.cs` lângă gramatică, apar clase duplicate și build-ul eșuează. Șterge-le și pune `"mode": "none"` la `antlr4.generation` în setările VS Code.
- **Teste noi** se pun în `tests/`, cu prima linie de forma `// Așteptat: ...`. Rulează cu `dotnet run -- --tests`.
- De întrebat profesorul: recursivitatea indirectă (`f` → `g` → `f`) se consideră recursivitate?

Taskurile ambelor etape sunt în [TASKS.md](TASKS.md).
