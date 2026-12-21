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

WS : [ \t\r\n]+ -> skip ;