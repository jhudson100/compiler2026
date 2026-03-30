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
                    //storage class must be static here
                    this.left.getResultLocation()!.copyToRegister(Register.rax,null);
                    Asm.emit(new OpCQO());
                    //storage class must be static here
                    this.right.getResultLocation()!.copyToRegister(Register.rbx,null);
                    Asm.emit(
                        new OpDiv(Register.rbx)
                    );
                    this.getResultLocation()!.copyFromRegister(Register.rdx, StorageClass.STATIC);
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
                    //storage class must be static here
                    this.left.getResultLocation()!.copyToRegister(Register.xmm0,null);
                    this.right.getResultLocation()!.copyToRegister(Register.xmm1,null);
                    Asm.emit(
                        new OpFMul( Register.xmm0, Register.xmm1 )
                    );
                    this.getResultLocation()!.copyFromRegister(Register.xmm0, StorageClass.STATIC);
                    break;
                case "/":
                case "%":
                    
                default:
                    throw new Exception();
            }

        }
    }

}
