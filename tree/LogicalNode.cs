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
            this.left.getResultLocation()!.moveToRegister(Register.rax);
            var lbl = new Label();
            Asm.emit( 
                new OpCmpRegImm(Register.rax,0),
                new OpJcc( "e", lbl)
            );
            this.right.genCode();
            this.right.getResultLocation()!.moveToRegister(Register.rax);
            Asm.emit(lbl);
            this.getResultLocation()!.moveFromRegister( Register.rax,StorageClass.STATIC);
        } else
        {
            throw new NotImplementedException();
        }
    }
}
