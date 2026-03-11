


using ASM;

public class FuncdefNode: TreeNode{

    public Token name;
    public StmtsNode stmts;
    public VarInfo? info;

    Label lbl = new();
    private FuncdefNode(Token name, StmtsNode stmts)
    {
        this.name=name;
        this.stmts=stmts;
    }

    public static FuncdefNode parse(Tokenizer T)
    {
        T.expect("FUNC");
        var name = T.expect("ID");
        SymbolTable.declare(name,new FuncType(),new GlobalLocation());
        T.expect("LPAREN");
        T.expect("RPAREN");
        VarType returnType;
        if( T.peek() == "COLON")
        {
            T.expect("COLON");
            returnType = VarType.fromToken(T.next());
        } else
        {
            returnType = new VoidType();
        }
        StmtsNode stmts = StmtsNode.parse(T);
        var f = new FuncdefNode(name, stmts );
        f.info = SymbolTable.lookup(name.lexeme,-1);
        return f;

    }

    public override List<TreeNode> getChildren()
    {
        List<TreeNode> L = new();
        L.AddRange(stmts);
        return L;
    }

    public override void typeCheck()
    {
        throw new NotImplementedException();
    }

    public override void genCode()
    {
        Asm.emit(
            new Comment( $" **************  {this.name.lexeme} ************"),
            this.lbl
        );
        this.stmts.genCode();
        Asm.emit(new Comment($" ************ End of {this.name.lexeme} *********"));
    }

}