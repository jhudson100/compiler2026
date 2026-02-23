public class Term: ExprNode {
    public Term(Token term): base(term){}

    public override List<TreeNode> getChildren()
    {
        return new();
    }

    public override void setType()
    {
        switch (this.token.sym)
        {
            case "NUM":
                this.type=VarType.Int;
                return;
            case "FNUM":
                this.type=VarType.Float;
                return;
            default:
                throw new Exception();
        }
    }

    public override void typeCheck()
    {
        throw new NotImplementedException();
    }
}
