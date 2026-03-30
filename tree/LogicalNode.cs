using ASM;

public class LogicalNode : BinaryOperator
{
    //AND or OR
    public LogicalNode(Token tok, ExprNode left, ExprNode right): 
        base(tok,left,right,
        [
            new(VarType.Bool, VarType.Bool)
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

    public override void genCode()
    {
        if( this.token.lexeme == "and" ){
            this.left.genCode();
            //storage class must be static here
            this.left.getResultLocation()!.copyToRegister(Register.rax,null);
            var lbl = new Label();
            Asm.emit( 
                new OpCmpRegImm(Register.rax,0),
                new OpJcc( "e", lbl)
            );
            this.right.genCode();
            //storage class must be static here
            this.right.getResultLocation()!.copyToRegister(Register.rax,null);
            Asm.emit(lbl);
            this.getResultLocation()!.copyFromRegister( Register.rax,StorageClass.STATIC);
        } else
        {
            throw new NotImplementedException();
        }
    }
}
