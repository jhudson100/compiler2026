public class LoopNode : StmtNode
{
    ExprNode expr;
    StmtsNode stmts;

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
}