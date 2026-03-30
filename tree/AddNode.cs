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
        this.type = this.left.type;
    }

    public override void typeCheck()
    {
        if( this.left.type != this.right.type )
            Utils.error($"Bad types for addition {this.token}");
        if( this.left.type == VarType.Bool )
            Utils.error($"Bad types for addition {this.token}");
        
        throw new NotImplementedException();
    }

    public override void genCode()
    {
        if( this.type == null )
            throw new Exception();
            
        if( this.type == VarType.Int ){
            this.left.genCode();
            this.right.genCode();
            this.left.getResultLocation()!.copyToRegister(Register.rax,null);
            this.right.getResultLocation()!.copyToRegister(Register.rbx,null);
            Asm.emit(
                new OpAdd(left:Register.rax, right:Register.rbx)
            );
            this.getResultLocation()!.copyFromRegister(Register.rax, StorageClass.STATIC);
        } else
        {
            throw new NotImplementedException();
        }
    }
}
