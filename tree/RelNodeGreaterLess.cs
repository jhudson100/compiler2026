public class RelNodeGreaterLess : BinaryOperator
{
    public RelNodeGreaterLess(Token tok, ExprNode left, ExprNode right): 
        base(tok,left,right,
        [
            new(VarType.Int, VarType.Bool),
            new(VarType.Float, VarType.Bool),
            new(VarType.String, VarType.Bool),
            new(VarType.Bool,VarType.Bool)
        ]

        ){}

    public override void typeCheck()
    {
        throw new NotImplementedException();
    }
}
