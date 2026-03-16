using ASM;

public class AddNode : BinaryOperator
{
    public AddNode(Token tok, ExprNode left, ExprNode right): 
        base(tok,left,right,
        [
            new(VarType.Int, VarType.Int),
            new(VarType.Float, VarType.Float),
            new(VarType.String, VarType.String)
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
        if( this.type == null )
            throw new Exception();
            
        if( this.type == VarType.Int ){
            this.left.genCode();
            this.right.genCode();
            this.left.getResultLocation()!.moveToRegister(Register.rax);
            this.right.getResultLocation()!.moveToRegister(Register.rbx);
            Asm.emit(
                new OpAdd(left:Register.rax, right:Register.rbx)
            );
            this.getResultLocation()!.moveFromRegister(Register.rax, StorageClass.STATIC);
        } else
        {
            throw new NotImplementedException();
        }
    }
}
