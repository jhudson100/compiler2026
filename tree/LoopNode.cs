
using ASM;

public class LoopNode : StmtNode
{
    ExprNode expr;
    StmtsNode stmts;
    public Label test = new Label();
    public Label endLoop = new Label();

    private LoopNode(ExprNode expr, StmtsNode stmts){
        this.expr=expr;
        this.stmts=stmts;
    }
    public static new LoopNode parse(Tokenizer T)
    {
        T.expect("WHILE");
        var expr = ExprNode.parse(T);
        var stmts = StmtsNode.parse(T);
        return new LoopNode(expr,stmts);
    }
    public override List<TreeNode> getChildren()
    {
        throw new NotImplementedException();
    }
    public override void typeCheck()
    {
        if( expr.type != VarType.Bool)
        {
            Utils.error("Error");
        }
    }

    public override void genCode()
    {
        Asm.emit( test );
        expr.genCode();     //loop expression
        expr.getResultLocation()!.moveToRegister(Register.rax);
        Asm.emit( new OpTest(Register.rax, Register.rax),
                  new OpJcc( "z", endLoop )
        );
        stmts.genCode();    //loop body
        Asm.emit( new OpJmp( test ) );
        Asm.emit( endLoop );
    }
}