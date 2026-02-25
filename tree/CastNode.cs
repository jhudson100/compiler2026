public class CastNode : BinaryOperator
{
    public CastNode(Token tok, ExprNode left, ExprNode right): 
        base(tok,left,right,
        []

        ){}

    public override void setType()
    {
        this.type = VarType.fromToken(this.right.token);
    }

    public override void typeCheck()
    {
        //look left.type and this.type
        //and verify they are compatible
        //left.type is what we're casting from
        //and this.type is what we're casting to
    }
}
