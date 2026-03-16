using System.Runtime.CompilerServices;
using ASM;

public class MulNode : BinaryOperator
{
    public MulNode(Token tok, ExprNode left, ExprNode right) : base(tok, left, right, []) { }

    public override void genCode()
    {
        if (this.type == null)
            throw new Exception();

        Asm.emit(new Comment($"Doing mulop at {this.token}"));

        this.left.genCode();
        this.right.genCode();

        if (this.type == VarType.Int)
        {

            switch (this.token.lexeme)
            {
                case "*":
                case "/":
                case "%":
                    this.left.getResultLocation()!.moveToRegister(Register.rax);
                    Asm.emit(new OpCQO());
                    this.right.getResultLocation()!.moveToRegister(Register.rbx);
                    Asm.emit(
                        new OpDiv(Register.rbx)
                    );
                    this.getResultLocation()!.moveFromRegister(Register.rdx, StorageClass.STATIC);
                    break;
                default:
                    throw new Exception();
            }
        }
        else
        {
            
            switch (this.token.lexeme)
            {
                case "*":
                    this.left.getResultLocation()!.moveToRegister(Register.xmm0);
                    this.right.getResultLocation()!.moveToRegister(Register.xmm1);
                    Asm.emit(
                        new OpFMul( Register.xmm0, Register.xmm1 )
                    );
                    this.getResultLocation()!.moveFromRegister(Register.xmm0, StorageClass.STATIC);
                    break;
                case "/":
                case "%":
                    
                default:
                    throw new Exception();
            }

        }
    }

}
