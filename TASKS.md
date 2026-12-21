# Tema 2 LFC: împărțirea muncii și taskuri

Compilator ANTLR pentru un mini-limbaj de programare. Lucrăm pe rând: întâi etapa 1, apoi etapa 2.

| | Persoana 1 (etapa 1) | Persoana 2 (etapa 2) |
|---|---|---|
| **Nume** | | |
| **Ce face** | Lexer, comentarii, lista de tokeni, parser, erori lexicale și sintactice | Visitor, variabile globale, lista de funcții, cele 14 reguli semantice |
| **Taskuri** | LFC-1 – LFC-12 | LFC-13 – LFC-19 |
| **Puncte (estimat)** | ~5,5p | ~3,5p |

Se adaugă 1p din oficiu. Baremul dă 2p pentru toate erorile la un loc; împărțirea lor între etape este o estimare.

## Cum lucrăm

- Luăm taskurile în ordine și punem codul lor în commit: `LFC-2: cuvinte cheie și identificatori`.
- Un pas terminat se bifează editând fișierul: `[ ]` devine `[x]`.
- Etapa 2 pornește de la tagul `etapa-1`.
- Testele se rulează cu `dotnet run -- --tests`, din folderul proiectului.

## Ce primește Persoana 2 la start

- Gramatica: `MiniLang.g4`, cu etichete `#Nume` pe fiecare alternativă din `statement` și `expr`
- Ce trebuie știut despre proiect: secțiunea „Pentru etapa 2” din `README.md`
- Lista comună de erori, scrisă în `errors.txt`; erorile semantice se adaugă tot acolo
- `tokens.txt`, generat la rulare, și programele din folderul `tests`

De întrebat profesorul: recursivitatea indirectă (`f` → `g` → `f`) se consideră recursivitate? Enunțul nu precizează.

## Etapa 1: Persoana 1

### LFC-1: Proiect ANTLR care pornește

Repo-ul există deja; aici se adaugă doar scheletul proiectului.

- [x] Creează proiectul și adaugă runtime-ul ANTLR 4; versiunea lui trebuie să fie aceeași cu a generatorului
- [x] Creează `MiniLang.g4` (gramatică unică, cu prima linie `grammar MiniLang;`)
- [x] Citește programul sursă din `input.txt`
- [x] Pune în `.gitignore` folderele de build și fișierele generate
- [x] Adaugă Persoana 2 în repo

**Gata când:** Proiectul se compilează după un `git clone` curat și afișează conținutul lui `input.txt`.

### LFC-2: Lexer: cuvinte cheie, identificatori, constante

**Barem:** 1,5p împreună cu LFC-3

- [x] Cele 11 cuvinte cheie: `int float double string const void if else for while return`
- [x] Constante întregi și reale, ca tokeni separați
- [x] Literali string între ghilimele, pe un singur rând
- [x] Identificatori, scriși după cuvintele cheie

```antlr
INT        : 'int' ;
// ... restul cuvintelor cheie
INT_LIT    : [0-9]+ ;
REAL_LIT   : [0-9]+ '.' [0-9]+ ;
STRING_LIT : '"' ( '\\' ~[\r\n] | ~["\\\r\n] )* '"' ;
ID         : [a-zA-Z_] [a-zA-Z_0-9]* ;
```

La lexeme de aceeași lungime câștigă regula scrisă prima, de aceea `ID` stă după cuvintele cheie. Minusul din `-5` rămâne operator și îl tratezi în parser. `main` nu este cuvânt cheie, ci un `ID` obișnuit.

**Gata când:** `int` devine `INT`, iar `integer` devine `ID`.

### LFC-3: Lexer: operatori și delimitatori

- [x] Aritmetici: `+ - * / %`
- [x] Relaționali: `< > <= >= == !=`
- [x] Logici: `&& || !`
- [x] Atribuire: `= += -= *= /= %=`
- [x] Incrementare și decrementare: `++ --`
- [x] Delimitatori: `( ) { } , ;`

ANTLR alege singur potrivirea cea mai lungă, deci `<=` nu se rupe în `<` și `=`. Dă nume fiecărui token (`PLUS`, `LE`), pentru că apar în lista de la LFC-6.

**Gata când:** `a+=b++;` dă exact `ID`, `+=`, `ID`, `++`, `;`.

### LFC-4: Spații albe și comentarii

**Barem:** 0,5p

- [x] Ignoră spații, taburi și rânduri noi
- [x] Ignoră comentariile `//`
- [x] Ignoră comentariile `/* */`, inclusiv pe mai multe rânduri

```antlr
WS            : [ \t\r\n]+ -> skip ;
LINE_COMMENT  : '//' ~[\r\n]* -> skip ;
BLOCK_COMMENT : '/*' .*? '*/' -> skip ;
```

**Gata când:** Un comentariu pe trei rânduri nu produce tokeni, iar numărul liniei de după el rămâne corect.

### LFC-5: Erori lexicale

**Barem:** Parte din cele 2p pentru erori

- [x] Caractere nepermise, de exemplu `@` sau `#`
- [x] Șir de caractere neînchis sau întins pe mai multe rânduri
- [x] Comentariu bloc neînchis
- [x] Adună erorile într-o listă comună: tip, linie, mesaj

```antlr
UNCLOSED_STRING  : '"' ( '\\' ~[\r\n] | ~["\\\r\n] )* -> channel(HIDDEN) ;
UNCLOSED_COMMENT : '/*' ( ~[*] | '*'+ ~[*/] )* '*'* -> channel(HIDDEN) ;
ERROR_CHAR       : . -> channel(HIDDEN) ;
```

`ERROR_CHAR` trebuie să fie ultima regulă din lexer. Canalul `HIDDEN` ține tokenii greșiți departe de parser, dar îi găsești în lista de tokeni. Un șir întins pe două rânduri poate da două erori: una la deschidere și una la ghilimeaua de final.

**Gata când:** Fiecare dintre cele trei situații dă un mesaj cu linia corectă.

### LFC-6: Lista de unități lexicale în fișier

**Barem:** 0,5p

- [x] Parcurge toți tokenii din `CommonTokenStream` după `fill()`
- [x] Scrie în `tokens.txt` câte un rând `<token, lexemă, linie>`
- [x] Sari peste `EOF` și peste tokenii de eroare

Numele tokenului vine din vocabularul lexerului, nu din numărul lui de tip.

**Gata când:** Pentru `int x = 5;` fișierul are cinci rânduri, primul fiind `<INT, int, 1>`.

### LFC-7: Parser: program, variabile globale, funcții

**Barem:** 2,5p împreună cu LFC-8 și LFC-9

- [x] `program`: oricâte declarații globale și funcții, apoi `EOF`
- [x] Declarație de variabilă, cu `const` și inițializare opționale
- [x] Funcție: tip returnat, nume, parametri, bloc
- [x] `void` permis doar ca tip returnat

```antlr
program      : ( varDecl SEMI | functionDecl )* EOF ;
varDecl      : CONST? type ID ( ASSIGN expr )? ;
functionDecl : returnType ID LPAREN paramList? RPAREN block ;
returnType   : type | VOID ;
```

Fără `EOF` la final, parserul se poate opri la mijlocul fișierului fără să anunțe nimic.

**Gata când:** Un program cu două variabile globale și două funcții goale dă un arbore fără erori.

### LFC-8: Parser: instrucțiuni și structuri de control

- [x] Bloc `{ }` cu declarații locale și instrucțiuni
- [x] `if` cu `else` opțional
- [x] `while`
- [x] `for`, cu fiecare dintre cele trei părți opțională
- [x] `return`, cu sau fără expresie
- [x] Atribuiri și apeluri de funcții ca instrucțiuni

La `if` imbricat, ANTLR leagă singur `else` de cel mai apropiat `if`.

**Gata când:** Merg `if` în `for` în `while`, precum și `for(;;)`.

### LFC-9: Parser: expresii și apeluri

- [x] Paranteze, constante, variabile
- [x] Apel de funcție cu zero sau mai multe argumente
- [x] `++` și `--`, prefix și postfix
- [x] Unari: `!` și `-`
- [x] Binari, în ordinea: `* / %`, `+ -`, relaționali, `== !=`, `&&`, `||`
- [x] Pune etichetă `#Nume` pe fiecare alternativă

```antlr
expr
  : LPAREN expr RPAREN                # ParenExpr
  | ID LPAREN argList? RPAREN         # CallExpr
  | ID op=(INC | DEC)                 # PostfixExpr
  | op=(INC | DEC) ID                 # PrefixExpr
  | op=(NOT | MINUS) expr             # UnaryExpr
  | expr op=(MUL | DIV | MOD) expr    # MulExpr
  | expr op=(PLUS | MINUS) expr       # AddExpr
  | expr op=(LT | GT | LE | GE) expr  # RelExpr
  | expr op=(EQ | NEQ) expr           # EqExpr
  | expr AND expr                     # AndExpr
  | expr OR expr                      # OrExpr
  | INT_LIT                           # IntExpr
  | REAL_LIT                          # RealExpr
  | STRING_LIT                        # StringExpr
  | ID                                # IdExpr
  ;
```

Alternativa scrisă mai sus are precedență mai mare. Etichetele creează câte o metodă separată în Visitor, exact ce trebuie în etapa 2.

**Gata când:** În arborele lui `1 + 2 * 3`, înmulțirea este sub adunare.

### LFC-10: Erori sintactice și fișierul de erori

**Barem:** Parte din cele 2p pentru erori

- [x] Scrie un error listener propriu pentru parser
- [x] Scoate listenerii impliciți cu `removeErrorListeners()`
- [x] Adaugă erorile în aceeași listă ca la LFC-5
- [x] Scrie totul în `errors.txt`, ordonat după linie

Pentru un `;` lipsă, ANTLR raportează adesea linia tokenului următor. Este normal.

**Gata când:** Un `;` lipsă apare în `errors.txt` cu linia raportată de ANTLR, iar programul nu se blochează.

### LFC-11: Teste pentru etapa 1

- [x] Un program corect care folosește toate construcțiile limbajului
- [x] Câte un fișier pentru fiecare eroare lexicală
- [x] Cel puțin trei erori sintactice: `;` lipsă, paranteză lipsă, expresie incompletă
- [x] Fișier gol și fișier doar cu comentarii

**Gata când:** Testele sunt în folderul `tests` din repo și toate dau rezultatul așteptat.

### LFC-12: Predarea către Persoana 2

- [x] README: cum se rulează, ce fișiere rezultă, unde este gramatica
- [x] Notează numele regulilor și etichetelor din `expr`
- [x] Notează cum se adaugă o eroare în lista comună
- [x] Pune totul pe `main` și creează tagul `etapa-1`
- [x] Persoana 2 clonează și rulează proiectul înainte ca Persoana 1 să intre în vacanță

**Gata când:** Persoana 2 a rulat proiectul pe calculatorul propriu.

## Etapa 2: Persoana 2

### LFC-13: Clasele de date și scheletul Visitorului

- [ ] Clase pentru variabilă, funcție și structură de control
- [ ] Visitor care parcurge tot programul
- [ ] Rulează analiza semantică doar dacă nu există erori sintactice

**Gata când:** Visitorul trece prin programul corect din teste fără excepții.

### LFC-14: Lista de variabile globale

**Barem:** 0,5p

- [ ] Tip, nume, valoare de inițializare
- [ ] Salvare în `globals.txt`

**Gata când:** Variabilele fără inițializare apar și ele, marcate clar.

### LFC-15: Lista de funcții

**Barem:** 1,5p

- [ ] Tip returnat, nume, parametri, main sau non-main
- [ ] Iterativă sau recursivă
- [ ] Variabile locale cu tip și valoare inițială
- [ ] Structuri de control `<structură, linie>`
- [ ] Salvare în `functions.txt`

**Gata când:** O funcție factorial recursivă apare ca recursivă, cu `if` și linia lui.

### LFC-16: Tipul unei expresii

- [ ] Stabilește ce conversii sunt acceptate, de exemplu `int` la `double`
- [ ] Întoarce tipul pentru constante, variabile, apeluri și operatori

**Gata când:** `1 + 2.5` are tip real, iar `"a"` are tip `string`.

### LFC-17: Reguli semantice: variabile

**Barem:** Parte din cele 2p pentru erori

- [ ] Variabile globale unice
- [ ] Variabile locale unice în funcție
- [ ] Fără conflict între locale și parametri
- [ ] Declarare înainte de utilizare
- [ ] Tip compatibil la inițializare
- [ ] Fără modificarea unei variabile `const`, inclusiv prin `+=` și `++`

**Gata când:** Fiecare regulă are un test care produce eroarea ei.

### LFC-18: Reguli semantice: funcții

**Barem:** Parte din cele 2p pentru erori

- [ ] Colectează întâi toate funcțiile, apoi verifică apelurile
- [ ] Funcții unice după nume și parametri
- [ ] Apeluri doar către funcții definite
- [ ] Exact o funcție `main`, care nu poate fi apelată
- [ ] Număr și tipuri corecte de argumente
- [ ] Tipul valorii returnate corespunde funcției
- [ ] Funcțiile non-void se încheie cu `return`

**Gata când:** Fiecare regulă are un test care produce eroarea ei.

### LFC-19: Verificarea finală

- [ ] Rulează toate testele din ambele etape
- [ ] Compară rezultatul cu fiecare punct din barem
- [ ] Explicați-vă reciproc codul înainte de prezentare

**Gata când:** Toate cele 7 puncte din barem sunt bifate.
