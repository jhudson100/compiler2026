public abstract class BinaryOperator : ExprNode{
    public ExprNode left;
    public ExprNode right;
    LegalOperand[] legal;
    protected BinaryOperator(
        Token tok,ExprNode left, ExprNode right,
        LegalOperand[] legal
        ) : base(tok)
    {
        this.left = left;
        this.right = right;
        this.legal = legal;
    }
    public override void setType()
    {
        if( legal.Length == 0 )
            return;
        if( this.left.type != this.right.type )
            Utils.error($"Type mismatch at {this.token}: {this.left.type} should equal {this.right.type}");
        foreach(var le in legal)
        {
            if( le.operandType == left.type)
            {
                this.type = le.resultType;
                return;
            }
        }
        Utils.error($"Bad type for operator {this.token}");
    }
    public override List<TreeNode> getChildren()
    {
        return new(){ left,right };
    }

    public override void typeCheck()
    {
        throw new NotImplementedException();
    }
    public override void setupCFG()
    {
        throw new NotImplementedException("Link this.entry to left.entry, left.exit to right.entry, right.exit to this.exit");
    }
}
