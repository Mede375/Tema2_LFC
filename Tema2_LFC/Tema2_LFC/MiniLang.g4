grammar MiniLang;

// ===== Reguli de parser =====
program : EOF ;

// ===== Reguli de lexer =====
INT : 'int' ;
WS  : [ \t\r\n]+ -> skip ;