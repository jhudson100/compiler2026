using ASM;

public class Temporary: ResultLocation {
    public readonly int number;
    public Temporary(int number){
        this.number=number;
    }

    public void copyToRegister(FloatRegister reg, IntRegister? klass)
    {
        //bonus functionality
        throw new NotImplementedException();
    }

    public void copyToRegister(IntRegister reg, IntRegister? klass)
    {
        Asm.emit(new OpMovRegIndReg(
            offset: -(this.number + 1) * 16,
            src: Register.rbp,
            dst: reg)
        );
        throw new NotImplementedException("Copy storage class to klass (if klass is not null)");
    }
    
    public void copyFromRegister(FloatRegister reg, StorageClass klass)
    {
        //bonus code
        throw new NotImplementedException();
    }

    public void copyFromRegister(IntRegister reg, StorageClass klass)
    {
        Asm.emit(new OpMovRegRegInd(
            src: reg,
            offset: -(this.number + 1) * 16,
            dst: Register.rbp));
        Asm.emit(new OpMovConstRegInd(
            src: (int)klass,
            offset: -(this.number + 1) * 16 + 8,
            dst: Register.rbp));
    }
    
    public void copyFromRegister(IntRegister reg, IntRegister klass)
    {
        Asm.emit(new OpMovRegRegInd(
            src: reg,
            offset: -(this.number + 1) * 16,
            dst: Register.rbp));
        Asm.emit(new OpMovRegRegInd(
            src: klass,
            offset: -(this.number + 1) * 16 + 8,
            dst: Register.rbp));
    }
}