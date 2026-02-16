public class ArrayNode : BinaryOperator
{
    public ArrayNode(Token tok, ExprNode left, ExprNode right): 
        base(tok,left,right,[]){}
}
