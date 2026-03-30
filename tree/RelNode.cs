using ASM;

public class RelNodeEqNeq : BinaryOperator
{
    public RelNodeEqNeq(Token tok, ExprNode left, ExprNode right): 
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
    public override void genCode()
    {
        this.left.genCode();
        this.right.genCode();
        
        if( this.type == VarType.Float)
        {
            //must be static storage
            this.left.getResultLocation()!.copyToRegister(Register.xmm0,null);
            this.right.getResultLocation()!.copyToRegister(Register.xmm1,null);
            string cc;
            switch( this.token.lexeme)
            {
                case "!=":
                    cc="neq";
                    break;
                default:
                    throw new Exception();
            }
            Asm.emit( 
                new OpCmpSD(cc, Register.xmm0, Register.xmm1),
                new OpMovRegReg(Register.xmm0, Register.rax),
                new OpAndRegConst(Register.rax, 1 )
            );
            this.getResultLocation()!.copyFromRegister(Register.rax,
                StorageClass.STATIC);
        }
    }
}
