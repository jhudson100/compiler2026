using ASM;

public class Variable : Term, ResultLocation, LValue
{
    VarInfo? info;

    public Variable(Token tok) : base(tok)
    {

    }

    public void moveFromRegister(IntRegister reg, StorageClass klass)
    {
        //we should never try to do this (bug!)
        throw new Exception();
    }

    public void moveToRegister(IntRegister reg)
    {
        this.info!.location.copyAddressToRegister(reg);
        Asm.emit(new OpMovRegIndReg(offset: 0, src: reg, dst: reg));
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
