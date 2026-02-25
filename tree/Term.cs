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
            case "TYPE":
                Utils.error("You can't use a type name here");
                throw new Exception();
            default:
                throw new Exception();
        }
    }

    public override void typeCheck()
    {
        throw new NotImplementedException();
    }
}

public class NoArgs : Term
{
    public NoArgs(): base(new Token("NO ARGUMENTS",-1,"")){}
}
 

public class CastType : Term {
    public CastType(Token tok): base(tok)
    {
    }
    public override void setType()
    {
        this.type = new NeverMatchesAnyType();
    }
}