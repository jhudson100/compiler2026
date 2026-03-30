using ASM;

public abstract class LoopNode : StmtNode
{
    protected ExprNode expr;
    protected StmtsNode stmts;
    public Label test = new Label();
    public Label endLoop = new Label();
    protected LoopNode(ExprNode expr, StmtsNode stmts)
    {
        this.expr = expr;
        this.stmts = stmts;
    }

    public override void typeCheck()
    {
        if (expr.type != VarType.Bool)
        {
            Utils.error("Error");
        }
    }

}