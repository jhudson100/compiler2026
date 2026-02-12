public abstract class ExprNode : TreeNode {
    public Token token;

    public readonly string unique;

    private static int ctr=0;
    
    protected ExprNode(Token tok){
        this.token=tok;
        this.unique = $"n{ctr++}";
    }

    class OpInfo{
        public readonly int precedence;
        
        //this represents a function that takes three arguments
        //(token, exprnode, exrnode) and returns an exprnode.
        public readonly Func<Token,ExprNode,ExprNode,ExprNode> maker;
        public OpInfo(int precedence, Func<Token,ExprNode,ExprNode,ExprNode> maker) { 
            this.precedence = precedence;
            this.maker=maker;
        }
    }

    static Dictionary<string, OpInfo > operators = new(){
        { "MULOP" , new( 200, (tok,left,right) => new MulNode(tok,left,right) ) },
        { "ADDOP" , new( 100, (Token tok, ExprNode left, ExprNode right ) => { return new AddNode(tok,left,right);} ) }
    };

    static bool isOperator(string sym){
        return operators.ContainsKey(sym);
    }

    public static ExprNode parse(Tokenizer T){
        
        var tokens = T.readUntil( "LBRACE", "$$", "$" );

        if( tokens.Count == 0 ){
            Utils.error($"Expected expression at line {T.getCurrentLine()}");
        }

        Stack<Token> operatorStack = new();
        Stack<ExprNode> termStack = new();
        foreach(Token t in tokens){
            if( t.sym == "NUM")
            {
                termStack.Push( new Term(t) );
            } else if( isOperator(t.sym) ){
                while( operatorStack.Count > 0 && operators[operatorStack.Peek().sym].precedence >=  operators[t.sym].precedence ){
                    applyOperator(operatorStack,termStack);
                }
                operatorStack.Push( t );
            } else {
                Utils.error($"Bad thing in expression: {t}");
            }
        }
        while( operatorStack.Count > 0 )
            applyOperator(operatorStack,termStack);
        
        if( termStack.Count != 1 )
            Utils.error($"Bad expression around {tokens[^1]}");
    
        return termStack.Pop();
    }
    static void applyOperator(Stack<Token> operatorStack, Stack<ExprNode> termStack)
    {
        var op = operatorStack.Pop();
        var right = termStack.Pop();
        var left = termStack.Pop();
        var newNode = operators[op.sym].maker(op,left,right);
        termStack.Push(newNode);
    }
}

public abstract class BinaryOperator : ExprNode{
    ExprNode left;
    ExprNode right;
    protected BinaryOperator(Token tok,ExprNode left, ExprNode right) : base(tok)
    {
        this.left = left;
        this.right = right;
    }
    public override List<TreeNode> getChildren()
    {
        return new(){ left,right };
    }
}

public class AddNode : BinaryOperator
{
    public AddNode(Token tok, ExprNode left, ExprNode right): base(tok,left,right){}
}

public class MulNode : BinaryOperator{
    public MulNode(Token tok,ExprNode left, ExprNode right): base(tok,left,right){}
}

public class Term: ExprNode {
    public Term(Token term): base(term){}

    public override List<TreeNode> getChildren()
    {
        return new();
    }
}
