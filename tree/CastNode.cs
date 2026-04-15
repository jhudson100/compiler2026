using ASM;

public class CastNode : BinaryOperator
{
    public CastNode(Token tok, ExprNode left, ExprNode right): 
        base(tok,left,right,
        []

        ){}

    public override void setType()
    {
        this.type = VarType.fromToken(this.right.token);
    }

    public override void typeCheck()
    {
        //look left.type and this.type
        //and verify they are compatible
        //left.type is what we're casting from
        //and this.type is what we're casting to
    }
    public override void genCode()
    {
        if( this.left.type == VarType.Int && this.right.token.lexeme == "string")
        {
            //first arg to C function -> rcx
            //second arg to C function -> rdx
            //third arg to C function -> r8
            this.left.genCode();
            //String* intToString(int64_t number, uint64_t* rsp, uint64_t* rbp) {
            this.left.getResultLocation()!.copyToRegister(Register.rcx,null);
            Asm.emit(
                new OpMovRegReg( src: Register.rsp, dst: Register.rdx),
                new OpMovRegReg( src: Register.rbp, dst: Register.r8),
                new OpSubRegConst( Register.rsp, 32 ) ,
                new OpCall( new Label("intToString") ),
                new OpAddRegConst( Register.rsp, 32 )
            );
            this.getResultLocation()!.copyFromRegister(Register.rax,
                StorageClass.HEAP);
        }
    }
}
