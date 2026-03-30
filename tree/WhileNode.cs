
using ASM;

public class WhileNode : LoopNode
{
    Token WHILE;

    private WhileNode(Token w, ExprNode expr, StmtsNode stmts) : base(expr,stmts){
        this.WHILE = w;
    }
    public static new WhileNode parse(Tokenizer T)
    {
        var w = T.expect("WHILE");
        var expr = ExprNode.parse(T);
        var stmts = StmtsNode.parse(T);
        return new WhileNode(w,expr,stmts);
    }
    public override List<TreeNode> getChildren()
    {
        throw new NotImplementedException();
    }

    public override void genCode()
    {
        Asm.emit(new Comment($"Begin loop {this.WHILE}"));
        Asm.emit( test );
        expr.genCode();     //loop expression
        
        //we know we don't need the storage class here
        expr.getResultLocation()!.copyToRegister(Register.rax,null);

        Asm.emit( new OpTest(Register.rax, Register.rax),
                  new OpJcc( "z", endLoop )
        );
        stmts.genCode();    //loop body
        Asm.emit( new OpJmp( test ) );
        Asm.emit( endLoop );
        Asm.emit(new Comment($"End loop {this.WHILE}"));
    }

    public override void setupCFG()
    {
        this.entry.addNext(this.expr.entry);
        this.expr.exit.addNext(this.stmts.entry);
        this.expr.exit.addNext(this.exit);
        this.stmts.exit.addNext(this.expr.entry);
    }
}