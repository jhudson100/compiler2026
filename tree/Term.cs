using ASM;

public class Term: ExprNode {
    public Term(Token term): base(term){}

    public override List<TreeNode> getChildren()
    {
        return new();
    }

    public override void setType()
    {
        switch (this.token.sym)
        {
            case "NUM":
                this.type=VarType.Int;
                return;
            case "FNUM":
                this.type=VarType.Float;
                return;
            case "STRINGCONSTANT":
                this.type = VarType.String;
                return;
            case "TYPE":
                Utils.error("You can't use a type name here");
                throw new Exception();
            default:
                throw new Exception();
        }
    }

    public override void typeCheck()
    {
        throw new NotImplementedException();
    }
   public override void genCode()
    {
        long v;
        switch (this.token.sym)
        {
            case "NUM":
                v = Int64.Parse(this.token.lexeme);
                Asm.emit(new OpMovConstReg(value: v, dst: Register.rax));
                this.temporary!.copyFromRegister(Register.rax, StorageClass.STATIC);
                return;
            case "FNUM":
                double d = Double.Parse(this.token.lexeme);
                v = BitConverter.DoubleToInt64Bits(d);
                Asm.emit(new OpMovConstReg(value: v, dst: Register.rax));
                this.temporary!.copyFromRegister(Register.rax, StorageClass.STATIC);
                return;
            case "STRINGCONSTANT":
                Asm.emit(new OpMovLabelAddrReg(
                            StringPool.add(this.token.lexeme) , 
                            dst: Register.rax));
                this.temporary!.copyFromRegister(Register.rax, StorageClass.STATIC);
                return;

            default:
                throw new NotImplementedException();
        }
    }
    public override void setupCFG()
    {
        this.entry.addNext(this.exit);
    }
}

public class NoArgs : Term
{
    public NoArgs(): base(new Token("NO ARGUMENTS",-1,"")){}
}
 

public class CastType : Term {
    public CastType(Token tok): base(tok)
    {
    }
    public override void setType()
    {
        this.type = new NeverMatchesAnyType();
    }
}