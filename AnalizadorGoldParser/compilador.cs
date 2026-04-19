
using System;
using System.IO;
using System.Runtime.Serialization;
using com.calitha.goldparser.lalr;
using com.calitha.commons;

namespace com.calitha.goldparser
{

    [Serializable()]
    public class SymbolException : System.Exception
    {
        public SymbolException(string message) : base(message)
        {
        }

        public SymbolException(string message,
            Exception inner) : base(message, inner)
        {
        }

        protected SymbolException(SerializationInfo info,
            StreamingContext context) : base(info, context)
        {
        }

    }

    [Serializable()]
    public class RuleException : System.Exception
    {

        public RuleException(string message) : base(message)
        {
        }

        public RuleException(string message,
                             Exception inner) : base(message, inner)
        {
        }

        protected RuleException(SerializationInfo info,
                                StreamingContext context) : base(info, context)
        {
        }

    }

    enum SymbolConstants : int
    {
        SYMBOL_EOF          = 0, // (EOF)
        SYMBOL_ERROR        = 1, // (Error)
        SYMBOL_WHITESPACE   = 2, // Whitespace
        SYMBOL_GUION        = 3, // guion
        SYMBOL_LETRA        = 4, // letra
        SYMBOL_NUMERO       = 5, // numero
        SYMBOL_DEPARTAMENTO = 6, // <DEPARTAMENTO>
        SYMBOL_ID           = 7, // <ID>
        SYMBOL_MUNICIPIO    = 8, // <MUNICIPIO>
        SYMBOL_PUESTO       = 9  // <PUESTO>
    };

    enum RuleConstants : int
    {
        RULE_DEPARTAMENTO_NUMERO_NUMERO_GUION = 0, // <DEPARTAMENTO> ::= numero numero guion <MUNICIPIO>
        RULE_MUNICIPIO_LETRA_LETRA_GUION      = 1, // <MUNICIPIO> ::= letra letra guion <PUESTO>
        RULE_PUESTO_LETRA_NUMERO_NUMERO_GUION = 2, // <PUESTO> ::= letra numero numero guion <ID>
        RULE_ID_NUMERO_NUMERO_NUMERO          = 3  // <ID> ::= numero numero numero
    };

    public class MyParser
    {
        private LALRParser parser;
        public string Resultado { get; private set; } = "";
        public bool Acepto { get; private set; } = false;

        public MyParser(string filename)
        {
            FileStream stream = new FileStream(filename,
                                               FileMode.Open, 
                                               FileAccess.Read, 
                                               FileShare.Read);
            Init(stream);
            stream.Close();
        }

        public MyParser(string baseName, string resourceName)
        {
            byte[] buffer = ResourceUtil.GetByteArrayResource(
                System.Reflection.Assembly.GetExecutingAssembly(),
                baseName,
                resourceName);
            MemoryStream stream = new MemoryStream(buffer);
            Init(stream);
            stream.Close();
        }

        public MyParser(Stream stream)
        {
            Init(stream);
        }

        private void Init(Stream stream)
        {
            CGTReader reader = new CGTReader(stream);
            parser = reader.CreateNewParser();
            parser.TrimReductions = false;
            parser.StoreTokens = LALRParser.StoreTokensMode.NoUserObject;

            parser.OnReduce += new LALRParser.ReduceHandler(ReduceEvent);
            parser.OnTokenRead += new LALRParser.TokenReadHandler(TokenReadEvent);
            parser.OnAccept += new LALRParser.AcceptHandler(AcceptEvent);
            parser.OnTokenError += new LALRParser.TokenErrorHandler(TokenErrorEvent);
            parser.OnParseError += new LALRParser.ParseErrorHandler(ParseErrorEvent);
        }

        public void Parse(string source)
        {
            Acepto = false;
            Resultado = "";
            parser.Parse(source);

        }

        private void TokenReadEvent(LALRParser parser, TokenReadEventArgs args)
        {
            try
            {
                args.Token.UserObject = CreateObject(args.Token);
            }
            catch (Exception e)
            {
                args.Continue = false;
                //todo: Report message to UI?
            }
        }

        private Object CreateObject(TerminalToken token)
        {
            switch (token.Symbol.Id)
            {
                case (int)SymbolConstants.SYMBOL_EOF :
                //(EOF)
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_ERROR :
                //(Error)
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_WHITESPACE :
                //Whitespace
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_GUION :
                //guion
                //todo: Create a new object that corresponds to the symbol
                return "-";

                case (int)SymbolConstants.SYMBOL_LETRA :
                //letra
                //todo: Create a new object that corresponds to the symbol
                return token.Text;

                case (int)SymbolConstants.SYMBOL_NUMERO :
                //numero
                //todo: Create a new object that corresponds to the symbol
                return token.Text;

                case (int)SymbolConstants.SYMBOL_DEPARTAMENTO :
                //<DEPARTAMENTO>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_ID :
                //<ID>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_MUNICIPIO :
                //<MUNICIPIO>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_PUESTO :
                //<PUESTO>
                //todo: Create a new object that corresponds to the symbol
                return null;

            }
            throw new SymbolException("Unknown symbol");
        }

        private void ReduceEvent(LALRParser parser, ReduceEventArgs args)
        {
            try
            {
                args.Token.UserObject = CreateObject(args.Token);
            }
            catch (Exception e)
            {
                args.Continue = false;
                //todo: Report message to UI?
            }
        }

        public static Object CreateObject(NonterminalToken token)
        {
            switch (token.Rule.Id)
            {
                case (int)RuleConstants.RULE_DEPARTAMENTO_NUMERO_NUMERO_GUION :
                //<DEPARTAMENTO> ::= numero numero guion <MUNICIPIO>
                //todo: Create a new object using the stored user objects.
                return $"Departamento: {token.Tokens[0]}{token.Tokens[1]}";

                case (int)RuleConstants.RULE_MUNICIPIO_LETRA_LETRA_GUION :
                //<MUNICIPIO> ::= letra letra guion <PUESTO>
                //todo: Create a new object using the stored user objects.
                return $"Municipio: {token.Tokens[0]}{token.Tokens[1]}";

                case (int)RuleConstants.RULE_PUESTO_LETRA_NUMERO_NUMERO_GUION :
                //<PUESTO> ::= letra numero numero guion <ID>
                //todo: Create a new object using the stored user objects.
                return $"Puesto: {token.Tokens[0]}{token.Tokens[1]}{token.Tokens[2]}";

                case (int)RuleConstants.RULE_ID_NUMERO_NUMERO_NUMERO :
                //<ID> ::= numero numero numero
                //todo: Create a new object using the stored user objects.
                return $"ID: {token.Tokens[0]}{token.Tokens[1]}{token.Tokens[2]}";

            }
            throw new RuleException("Regla desconocida");
        }

        private void AcceptEvent(LALRParser parser, AcceptEventArgs args)
        {
            //todo: Use your fully reduced args.Token.UserObject
            Acepto = true;
            Resultado = "✅ Código válido. Análisis exitoso.";
        }

        private void TokenErrorEvent(LALRParser parser, TokenErrorEventArgs args)
        {
            Acepto = false;
            Resultado = $"❌ Error léxico: token inesperado '{args.Token}'";
        }

        private void ParseErrorEvent(LALRParser parser, ParseErrorEventArgs args)
        {
            Acepto = false;
            Resultado = $"❌ Error sintáctico: token inesperado '{args.UnexpectedToken}'";
        }


    }
}
