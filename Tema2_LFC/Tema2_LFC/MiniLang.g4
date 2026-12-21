grammar MiniLang;

// ===== Reguli de parser =====

program
    : ( varDecl SEMI | functionDecl )* EOF
    ;

// --- Declarații (LFC-7) ---
varDecl
    : CONST? type ID ( ASSIGN expr )?
    ;

type
    : INT | FLOAT | DOUBLE | STRING
    ;

returnType
    : type | VOID
    ;

functionDecl
    : returnType ID LPAREN paramList? RPAREN block
    ;

paramList
    : param ( COMMA param )*
    ;

param
    : type ID
    ;

// --- Instrucțiuni (LFC-8) ---
block
    : LBRACE statement* RBRACE
    ;

statement
    : varDecl SEMI                                                        # VarDeclStmt
    | assignment SEMI                                                     # AssignStmt
    | expr SEMI                                                           # ExprStmt
    | IF LPAREN expr RPAREN statement ( ELSE statement )?                 # IfStmt
    | WHILE LPAREN expr RPAREN statement                                  # WhileStmt
    | FOR LPAREN forInit? SEMI expr? SEMI forUpdate? RPAREN statement     # ForStmt
    | RETURN expr? SEMI                                                   # ReturnStmt
    | block                                                               # BlockStmt
    | SEMI                                                                # EmptyStmt
    ;

assignment
    : ID op=( ASSIGN | PLUS_ASSIGN | MINUS_ASSIGN
            | MUL_ASSIGN | DIV_ASSIGN | MOD_ASSIGN ) expr
    ;

forInit
    : varDecl | assignment | expr
    ;

forUpdate
    : assignment | expr
    ;

// --- Expresii (LFC-9), prioritatea scade de sus în jos ---
expr
    : LPAREN expr RPAREN                        # ParenExpr
    | ID LPAREN argList? RPAREN                 # CallExpr
    | ID op=( INC | DEC )                       # PostfixExpr
    | op=( INC | DEC ) ID                       # PrefixExpr
    | op=( NOT | MINUS ) expr                   # UnaryExpr
    | expr op=( MUL | DIV | MOD ) expr          # MulExpr
    | expr op=( PLUS | MINUS ) expr             # AddExpr
    | expr op=( LT | GT | LE | GE ) expr        # RelExpr
    | expr op=( EQ | NEQ ) expr                 # EqExpr
    | expr AND expr                             # AndExpr
    | expr OR expr                              # OrExpr
    | INT_LIT                                   # IntExpr
    | REAL_LIT                                  # RealExpr
    | STRING_LIT                                # StringExpr
    | ID                                        # IdExpr
    ;

argList
    : expr ( COMMA expr )*
    ;

// ===== Reguli de lexer =====

// Cuvinte cheie: OBLIGATORIU înainte de ID
INT    : 'int' ;
FLOAT  : 'float' ;
DOUBLE : 'double' ;
STRING : 'string' ;
CONST  : 'const' ;
VOID   : 'void' ;
IF     : 'if' ;
ELSE   : 'else' ;
FOR    : 'for' ;
WHILE  : 'while' ;
RETURN : 'return' ;

// Constante și literali
REAL_LIT   : [0-9]+ '.' [0-9]+ ( [eE] [+-]? [0-9]+ )? ;
INT_LIT    : [0-9]+ ;
STRING_LIT : '"' ( '\\' ~[\r\n] | ~["\\\r\n] )* '"' ;

// Identificatori
ID : [a-zA-Z_] [a-zA-Z_0-9]* ;

// Operatori de atribuire compuși
PLUS_ASSIGN  : '+=' ;
MINUS_ASSIGN : '-=' ;
MUL_ASSIGN   : '*=' ;
DIV_ASSIGN   : '/=' ;
MOD_ASSIGN   : '%=' ;

// Incrementare și decrementare
INC : '++' ;
DEC : '--' ;

// Operatori relaționali
LE  : '<=' ;
GE  : '>=' ;
EQ  : '==' ;
NEQ : '!=' ;
LT  : '<' ;
GT  : '>' ;

// Operatori logici
AND : '&&' ;
OR  : '||' ;
NOT : '!' ;

// Operatori aritmetici
PLUS  : '+' ;
MINUS : '-' ;
MUL   : '*' ;
DIV   : '/' ;
MOD   : '%' ;

// Atribuire simplă
ASSIGN : '=' ;

// Delimitatori
LPAREN : '(' ;
RPAREN : ')' ;
LBRACE : '{' ;
RBRACE : '}' ;
COMMA  : ',' ;
SEMI   : ';' ;

// Spații albe și comentarii (LFC-4)
WS            : [ \t\r\n]+ -> skip ;
LINE_COMMENT  : '//' ~[\r\n]* -> skip ;
BLOCK_COMMENT : '/*' .*? '*/' -> skip;

// ===== Erori lexicale (OBLIGATORIU la final) =====
UNCLOSED_STRING  : '"' ( '\\' ~[\r\n] | ~["\\\r\n] )* -> channel(HIDDEN) ;
UNCLOSED_COMMENT : '/*' ( ~[*] | '*'+ ~[*/] )* '*'* -> channel(HIDDEN) ;
ERROR_CHAR       : . -> channel(HIDDEN) ;