public class CommaNode : BinaryOperator
{
    public CommaNode(Token tok, ExprNode left, ExprNode right): 
        base(tok,left,right,
        []
        ){}

    public override void setType()
    {
        //no-op
    }

    public override void typeCheck()
    {
        //no-op
    }
}
