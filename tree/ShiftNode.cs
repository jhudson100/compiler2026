using System.IO.Compression;
using ASM;

public class ShiftNode : BinaryOperator
{
    public ShiftNode(Token tok, ExprNode left, ExprNode right) :
        base(tok, left, right,
        [
            new(VarType.Int, VarType.Int)
        ]

        )
    { }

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
        if (this.type == null)
            throw new Exception();

        this.left.genCode();
        this.right.genCode();
        //must be static storage
        this.left.getResultLocation()!.copyToRegister(Register.rax,null);
        this.right.getResultLocation()!.copyToRegister(Register.rcx,null);

        switch (this.token.lexeme)
        {
            case "<<":
            case ">>":
            case ">>>":
                //right shift logical
                Asm.emit(
                    new OpShiftRightLogical(reg: Register.rax),
                    new OpXor(Register.rdx, Register.rdx),
                    new OpCmpRegImm( Register.rcx, 63 ),
                    new OpCmovCC( "gt", src: Register.rdx, dst: Register.rax)
                );
                break;
            default: 
                throw new Exception();
        }
        this.getResultLocation()!.copyFromRegister(Register.rax, StorageClass.STATIC);
    }
}
