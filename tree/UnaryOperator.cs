public abstract class UnaryOperator : ExprNode{
    protected ExprNode expr;
    LegalOperand[] legal;
    protected UnaryOperator(
        Token tok,ExprNode left,
        LegalOperand[] legal
        ) : base(tok)
    {
        throw new NotImplementedException();
    }
    public override void setType()
    {
        throw new NotImplementedException();
    }
    public override List<TreeNode> getChildren()
    {
        throw new NotImplementedException();
    }

    public override void typeCheck()
    {
        throw new NotImplementedException();
    }
    public override void setupCFG()
    {
        this.entry.addNext( this.expr.entry );
        this.expr.exit.addNext(this.exit);
    }
}
