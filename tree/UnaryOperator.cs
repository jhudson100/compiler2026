public abstract class UnaryOperator : ExprNode{
    protected ExprNode right;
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
}
