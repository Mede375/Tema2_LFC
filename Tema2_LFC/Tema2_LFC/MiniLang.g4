grammar MiniLang;

// ===== Reguli de parser =====
program : EOF ;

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