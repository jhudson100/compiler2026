using ASM;

public class NegateNode : UnaryOperator{
    public NegateNode(Token tok, ExprNode right): base(tok,right,[]){}

    public override void genCode()
    {
        this.expr.genCode();
        if( this.type == VarType.Int ){
            //must be static storage
            this.expr.getResultLocation().copyToRegister(Register.rax,null);
            Asm.emit( 
                new OpNeg(Register.rax)
            );
            this.getResultLocation().copyFromRegister( Register.rax, StorageClass.STATIC);
        } else
        {
            throw new NotImplementedException();
        }
    }
}
