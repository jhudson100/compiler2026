using ASM;

public class Variable : Term, ResultLocation, LValue
{
    public VarInfo? info;

    public Variable(Token tok) : base(tok)
    {

    }

    public void copyFromRegister(FloatRegister reg, StorageClass klass)
    {
        //bonus
        throw new NotImplementedException();
    }


    public void copyFromRegister(IntRegister reg, StorageClass klass)
    {
        //we should never try to do this (bug!)
        throw new Exception();
    }

    public void copyFromRegister(IntRegister reg, IntRegister? klass)
    {
        //we should never try to do this (bug!)
        throw new Exception();
    }

    public void copyToRegister(IntRegister reg, IntRegister? klass)
    {
        this.info!.location.copyAddressToRegister(reg);
        Asm.emit(new OpMovRegIndReg(offset: 0, src: reg, dst: reg));
        if(klass != null )
            Asm.emit(new OpMovRegIndReg(offset: 8, src: reg, dst: klass));
    }

    public void copyToRegister(FloatRegister reg, IntRegister? klass)
    {
        //bonus
        throw new NotImplementedException();
    }

    void figureOutVarInfo()
    {
        if (this.info == null)
        {
            string varname = this.token.lexeme;
            this.info = SymbolTable.lookup(varname, -1); //fixme: use correct line number
        }
    }

    public override void genCode()
    {
        //nothing to do
    }

    public void copyAddressToRegister(IntRegister reg)
    {
        this.info!.location.copyAddressToRegister(reg);

    }
}
