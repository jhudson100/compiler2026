public class AddNode : BinaryOperator
{
    public AddNode(Token tok, ExprNode left, ExprNode right): 
        base(tok,left,right,
        [
            new(VarType.Int, VarType.Int),
            new(VarType.Float, VarType.Float),
            new(VarType.String, VarType.String)
        ]

        ){}

    public override void setType()
    {
        throw new NotImplementedException();
    }

    public override void typeCheck()
    {
        throw new NotImplementedException();
    }
}
