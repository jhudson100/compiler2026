public class ArrayNode : BinaryOperator
{
    public ArrayNode(Token tok, ExprNode left, ExprNode right): 
        base(tok,left,right,[]){}

    public override void setType()
    {
        throw new NotImplementedException();
    }

    public override void typeCheck()
    {
        throw new NotImplementedException();
    }
}
