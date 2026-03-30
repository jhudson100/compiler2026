public abstract class ExprNode : StmtNode
{

    public Temporary? temporary;

    public Token token;

    public readonly string unique;

    private static int ctr = 0;

    enum AutomatonState
    {
        EXPECTING_TERM_OR_PREFIX_OP,        //q0
        EXPECTING_INFIX_OR_POSTFIX_OP       //q1
    }

    public VarType? type = null;
    public abstract void setType();


    protected ExprNode(Token tok)
    {
        this.token = tok;
        this.unique = $"n{ctr++}";
    }

    enum Associativity
    {
        LEFT, RIGHT, NONE
    }

    public void toJson(StreamWriter w)
    {
        w.Write("{");
        w.Write($"\"token\": \"{this.token.lexeme}\" ,");
        w.Write("\"children\": [");
        var c = this.getChildren();
        for (int i = 0; i < c.Count; ++i)
        {
            if (i != 0)
                w.Write(",");
            //recursive magic happens here
            (c[i] as ExprNode)!.toJson(w);
        }
        w.Write("]");
        w.Write("}");
    }

    class OpInfo
    {
        public readonly int precedence;
        public readonly Associativity assoc;
        public readonly int arity;

        //this represents a function that takes three arguments
        //(token, exprnode, exrnode) and returns an exprnode.
        public readonly Func<Token, ExprNode, ExprNode, ExprNode> maker;
        public OpInfo(int precedence, Associativity assoc, Func<Token, ExprNode, ExprNode, ExprNode> maker)
        {
            this.precedence = precedence;
            this.assoc = assoc;
            this.maker = maker;
            this.arity=-1;      //bogus; implement this!
            throw new NotImplementedException("Implement arity");
        }
        public OpInfo(int precedence, Associativity assoc, Func<Token, ExprNode, ExprNode> maker)
        {
            throw new NotImplementedException();
        }

    }

    static Dictionary<string, OpInfo> operators = new(){
        { "POWOP" , new( 300, Associativity.RIGHT, (tok,left,right) => new PowNode(tok,left,right) ) },
        { "NEGATE", new( 250, Associativity.RIGHT, (tok,right) => new NegateNode(tok,right) ) },
        { "MULOP" , new( 200, Associativity.LEFT,  (tok,left,right) => new MulNode(tok,left,right) ) },
        { "ADDOP" , new( 100, Associativity.LEFT,  (tok,left,right) => new AddNode(tok,left,right) ) },
        { "SUBOP" , new( 100, Associativity.LEFT,  (tok,left,right) => new AddNode(tok,left,right) ) },
        { "EQNEQOP" , new( 50, Associativity.NONE,  (tok,left,right) => new RelNodeEqNeq(tok,left,right) ) },
        { "GLOP" , new( 50, Associativity.NONE,  (tok,left,right) => new RelNodeGreaterLess(tok,left,right) ) }
    };

    static bool isOperator(string sym)
    {
        return operators.ContainsKey(sym);
    }

    static void applyOperatorWhileTrue(Stack<Token> operatorStack, Stack<ExprNode> termStack,
                    Func<int, bool> f)
    {
        while (true)
        {
            if (operatorStack.Count == 0)
                return;
            //if( thing on stack is binary and the incoming is unary )
            //    return;
            bool shouldApply = f(operators[operatorStack.Peek().sym].precedence);
            if (!shouldApply)
                return;
            applyOperator(operatorStack, termStack);
        }
    }

    public static new ExprNode parse(Tokenizer T)
    {

        var tokens = T.readUntil("LBRACE", "$$", "$");
        AutomatonState state = AutomatonState.EXPECTING_TERM_OR_PREFIX_OP;

        if (tokens.Count == 0)
        {
            Utils.error($"Expected expression at line {T.getCurrentLine()}");
        }

        Stack<Token> operatorStack = new();
        Stack<ExprNode> termStack = new();
        foreach (Token t in tokens)
        {

            handleToken(t, termStack, operatorStack, ref state);
            if (false)  //dummy, need to fill this in
            {
                //handleToken(new Token("func-call", ...), ref state);
            }
        }

        while (operatorStack.Count > 0)
            applyOperator(operatorStack, termStack);

        if (termStack.Count != 1)
            Utils.error($"Bad expression around {tokens[^1]}");

        return termStack.Pop();
    }

    static void handleToken(Token t, Stack<ExprNode> termStack, Stack<Token> operatorStack, ref AutomatonState state)
    {
        if (t.sym == "SUBOP" && state == AutomatonState.EXPECTING_TERM_OR_PREFIX_OP)
        {
            t.sym = "NEGATE";
        }




        if (t.sym == "NUM" || t.sym == "ID" || t.sym == "FNUM" || t.sym == "BOOLCONSTANT" || t.sym == "STRINGCONSTANT" || t.sym == "TYPE")
        {
            if (state == AutomatonState.EXPECTING_TERM_OR_PREFIX_OP)
            {
                if (t.sym == "ID")
                    termStack.Push(new Variable(t));
                else if (t.sym == "TYPE")
                    termStack.Push(new CastType(t));
                else
                    termStack.Push(new Term(t));
                state = AutomatonState.EXPECTING_INFIX_OR_POSTFIX_OP;
            }
            else
            {
                Utils.error("blah");
            }
        }
        else if (t.sym == "LPAREN")
        {
            if (state == AutomatonState.EXPECTING_TERM_OR_PREFIX_OP)
            {
                operatorStack.Push(t);
                //don't change states
            }
            else
            {
                Utils.error("blah");
            }
        }
        else if (t.sym == "RPAREN")
        {
            if (state == AutomatonState.EXPECTING_INFIX_OR_POSTFIX_OP)
            {
                //...pop operators and apply until LPAREN bubbles to top of the stack...
                //don't change states
            }
            else
            {
                Utils.error("blah");
            }
        }
        else if (isOperator(t.sym))
        {

            var opinfo = operators[t.sym];
            if (opinfo.arity == 2)
            {
                if (state == AutomatonState.EXPECTING_INFIX_OR_POSTFIX_OP)
                {
                    state = AutomatonState.EXPECTING_TERM_OR_PREFIX_OP;
                }
                else
                {
                    Utils.error("Expecting infix operator here");
                }
            }
            else
            {
                //unary operator
                if (state == AutomatonState.EXPECTING_TERM_OR_PREFIX_OP)
                {
                    if (opinfo.assoc == Associativity.RIGHT)
                    {
                        //ok: it is a prefix operator. Example: ~7
                        //no state transition
                    }
                    else
                    {
                        //it is a postfix operator (ex: x++)
                        Utils.error("error");
                    }
                }
                else if (state == AutomatonState.EXPECTING_INFIX_OR_POSTFIX_OP)
                {
                    if (opinfo.assoc == Associativity.LEFT)
                    {
                        //ok: it is a postfix operator (ex: x++)
                        //no state transition because we can repeat the operator
                    }
                    else
                    {
                        //it is a prefix operator (ex: ~3)
                        Utils.error("error");
                    }
                }
            }

            var tprecedence = operators[t.sym].precedence;
            switch (operators[t.sym].assoc)
            {
                case Associativity.LEFT:
                    applyOperatorWhileTrue(operatorStack, termStack, (stackPrecedence) =>
                        stackPrecedence >= tprecedence
                    );
                    break;
                case Associativity.NONE:
                case Associativity.RIGHT:
                    applyOperatorWhileTrue(operatorStack, termStack, (stackPrecedence) =>
                        stackPrecedence > tprecedence
                    );
                    if (operators[t.sym].assoc == Associativity.NONE)
                    {
                        //if stack top sym == t.sym: error
                    }
                    break;
                default:
                    throw new Exception();
            }
            operatorStack.Push(t);
        }
        else
        {
            Utils.error($"Bad thing in expression: {t}");
        }
    }
    static void applyOperator(Stack<Token> operatorStack, Stack<ExprNode> termStack)
    {
        var op = operatorStack.Pop();
        var right = termStack.Pop();
        var left = termStack.Pop();
        var newNode = operators[op.sym].maker(op, left, right);
        termStack.Push(newNode);
    }

    public static bool canParse(Tokenizer T)
    {
        var t = T.peek();
        switch (t)
        {
            case "NUM":
            case "FNUM":
            case "STRINGCONST":  //or STRINGCONSTANT
            case "BOOLCONST":
            case "ID":
            case "LPAREN":
            case "SUBOP":
            case "ADDOP":   //maybe
            case "BITNOTOP":    // ~
            case "BOOLNOTOP":   // 'not'
                return true;
        }
        return false;
    }

    public virtual ResultLocation getResultLocation()
    {
        if(this.temporary == null )
            throw new Exception();
        return this.temporary;
    }
}

public class LegalOperand
{
    public VarType operandType;
    public VarType resultType;
    public LegalOperand(VarType op, VarType res)
    {
        this.operandType = op;
        this.resultType = res;
    }
}