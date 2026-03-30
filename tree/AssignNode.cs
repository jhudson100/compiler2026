using ASM;

public class AssignNode : BinaryOperator
{
    public AssignNode(Token tok, ExprNode left, ExprNode right): 
        base(tok,left,right,[]
        ){}

    public override void setType()
    {
        this.type = VarType.Void;
    }

    public override void typeCheck()
    {
        if( this.left.type != this.right.type )
            Utils.error($"Bad types for addition {this.token}");
    }

    public override void genCode()
    {
        this.right.genCode();
        var V = this.left as Variable ;
        if( V == null)
        {
            Utils.error($"Trying to assign to non-variable at {this.token}");
        }

        //get the address of our destination variable to rax
        V.copyAddressToRegister(Register.rax);

        //move the value of the temporary into rbx
        this.right.getResultLocation()!.copyToRegister(Register.rbx, Register.rcx);

        //copy value of temporary into our destination variable
        Asm.emit( new OpMovRegRegInd(src:Register.rbx,
                dst:Register.rax, offset: 0));
    
        throw new NotImplementedException("FIXME: Not copying storage class");
    }
}
