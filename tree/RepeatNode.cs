
using ASM;

public class RepeatNode : LoopNode
{
    Token REPEAT,UNTIL;

    private RepeatNode(Token repeat_, Token until_, ExprNode expr, StmtsNode stmts) : base(expr,stmts){
        this.REPEAT = repeat_;
        this.UNTIL = until_;
    }
    public static new RepeatNode parse(Tokenizer T)
    {
        var r = T.expect("REPEAT");
        var stmts = StmtsNode.parse(T);
        var u = T.expect("UNTIL");
        var expr = ExprNode.parse(T);
        return new RepeatNode(r,u,expr,stmts);
    }
    public override List<TreeNode> getChildren()
    {
        return new(){this.stmts,this.expr};
    }

    public override void genCode()
    {
        throw new NotImplementedException();
    }

    public override void setupCFG()
    {
        throw new NotImplementedException();
    }
}