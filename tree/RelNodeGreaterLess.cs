using ASM;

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
    public override void genCode()
    {
        left.genCode();
        right.genCode();
        //must be static storage
        left.getResultLocation()!.copyToRegister(Register.rax,null);
        right.getResultLocation()!.copyToRegister(Register.rbx,null);
        Asm.emit(new OpXor(Register.rcx,Register.rcx));
        Asm.emit(new OpXor(Register.rdx,Register.rdx));
        Asm.emit(new OpInc(Register.rdx));
        Asm.emit(new OpCmpRegReg(Register.rax, Register.rbx));
        switch (this.token.lexeme)
        {
            case ">":
                Asm.emit(new OpCmovCC("g", Register.rdx, Register.rcx));
                break;
            default:
                throw new Exception();
        }
        this.getResultLocation()!.copyFromRegister(Register.rcx,StorageClass.STATIC);
        
    }
}
