using ASM;

public class FuncCall : BinaryOperator
{
    public FuncCall(Token tok, ExprNode left, ExprNode right) :
        base(tok, left, right,
        []
        )
    { }

    public override void setType()
    {
        var ftype = left.type as FuncType;
        if (ftype == null)
        {
            Utils.error("Trying to call non-function");
            // throw new Exception();//bogus
        }
        this.type = ftype.returnType;
    }

    public override void typeCheck()
    {
        //gather up parameters (just their types)
        List<VarType> ptypes = new();

        if (this.right as NoArgs != null)
        {
            //this function call has no arguments
        }
        else if (this.right.token.sym != "COMMA")
        {
            //one argument
            if (this.right.type == null)
            {
                //compiler logic error
                //internal compiler errors
                //ICE
                throw new Exception();
            }
            ptypes.Add(this.right.type);
        }
        else
        {
            gatherParameters(ptypes, this.right);
        }
        var ftype = left.type as FuncType;
        //use ftype.parameters and verify count matches
        //ptypes count and each thing matches
        //the thing in ptypes
    }
    private void gatherParameters(List<VarType> ptypes, ExprNode e)
    {
        var c = e as CommaNode;
        if (c == null)
            throw new Exception();  //ICE


        var cl = c.left as CommaNode;
        if (cl == null)
            gatherParameters(ptypes, c.left);
        else
        {
            if (c.left.type == null)
                throw new Exception();  //ICE
            ptypes.Add(c.left.type);
        }

        if (c.right.type == null)
            throw new Exception();  //ICE

        ptypes.Add(c.right.type);

    }


    public override void genCode()
    {
        if (this.right as NoArgs != null)
        {
            //nothing to do
        }
        else
        {
            ExprNode n = this.left;
            while ((n as CommaNode) != null)
            {
                //push right child's value to stack
                (n as CommaNode)!.right.genCode();
                (n as CommaNode)!.right.getResultLocation()!.copyToRegister(Register.rax, Register.rbx);
                Asm.emit(new OpPushReg(Register.rbx)); //storage class
                Asm.emit(new OpPushReg(Register.rax)); //value
                n = (n as CommaNode)!.left;
            }
            //push n's value to stack
            throw new NotImplementedException("FINISH THIS");

        }
        Variable? fname = this.left as Variable;
        if (fname == null)
        {
            throw new Exception("This should not happen yet");
        }

        var ftype = fname.info!.type as FuncType;
        if (ftype == null)
            Utils.error($"Can't use a non function as a function at line {this.token.line}");

        if (ftype.builtin)
        {
            Asm.emit(
                new OpMovRegReg(src: Register.rsp, dst: Register.rcx),
                new OpSubRegConst(Register.rsp, 32)
                );
        }
        Asm.emit(new OpCall(ftype.declarer.lbl));

        if (ftype.returnType == VarType.Void)
        {
            //nothing to do
        }
        else if (ftype.returnType == VarType.Int || ftype.returnType == VarType.Bool || ftype.returnType == VarType.String)
        {
            if (ftype.builtin)
                this.getResultLocation()!.copyFromRegister(Register.rax, StorageClass.STATIC);
            else
                this.getResultLocation()!.copyFromRegister(Register.rax, Register.rbx);
        }
        else
        {
            throw new NotImplementedException();
        }

        if (ftype.builtin)
        {
            Asm.emit(
                new OpAddRegConst(Register.rsp, 32)
                );
        }

        if (ftype.parameters.Count > 0)
            Asm.emit(new OpAddRegConst(Register.rsp, 16 * ftype.parameters.Count));
    }

}