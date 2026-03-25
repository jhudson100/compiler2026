using ASM;

public class FuncdefNode: TreeNode{

    public Token name;
    public StmtsNode stmts;
    public VarInfo? info;

    public int maxTemporaries=0;
    public int numLocals=0;

    public static FuncdefNode? currentFunction = null;

    Label lbl = new();
    private FuncdefNode(Token name)
    {
        this.name=name;
        this.stmts = null!;     //will init later
    }

    public static FuncdefNode parse(Tokenizer T)
    {
        T.expect("FUNC");
        var name = T.expect("ID");
        var f = new FuncdefNode(name );
        currentFunction = f;

        //LocalLocation.resetCounter();
        ParameterLocation.resetCounter();
        SymbolTable.declare(name,new FuncType(new VoidType()),new GlobalLocation());
        SymbolTable.addScope();
        T.expect("LPAREN");

        //this is the place where we create ParameterLocation's
        //and assign them to variables

        T.expect("RPAREN");
        VarType returnType;
        if( T.peek() == "COLON")
        {
            T.expect("COLON");
            returnType = VarType.fromToken(T.next());
        }
        StmtsNode stmts = StmtsNode.parse(T);
        SymbolTable.removeScope();
        f.info = SymbolTable.lookup(name.lexeme,-1);
        currentFunction = null;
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
            this.lbl,
            new Comment( "function prologue"),
            new OpPushReg(Register.rbp),
            new OpMovRegReg( src: Register.rsp, dst: Register.rbp ),
            new Comment( $"Allocate space for {this.maxTemporaries} temporaries and {this.numLocals} locals"),
            new OpSubRegConst(Register.rsp, 
                    (this.maxTemporaries+this.numLocals) * 16)
        );
        this.stmts.genCode();
        Asm.emit(new Comment($" ************ End of {this.name.lexeme} *********"));
    }

}