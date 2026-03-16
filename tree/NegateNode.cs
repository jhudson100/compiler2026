using ASM;

public class NegateNode : UnaryOperator{
    public NegateNode(Token tok, ExprNode right): base(tok,right,[]){}

    public override void genCode()
    {
        this.right.genCode();
        if( this.type == VarType.Int ){
            this.right.getResultLocation().moveToRegister(Register.rax);
            Asm.emit( 
                new OpNeg(Register.rax)
            );
            this.getResultLocation().moveFromRegister( Register.rax, StorageClass.STATIC);
        } else
        {
            throw new NotImplementedException();
        }
    }
}
