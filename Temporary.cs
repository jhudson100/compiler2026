using ASM;

public class Temporary: ResultLocation {
    public readonly int number;
    public Temporary(int number){
        this.number=number;
    }

    public void moveToRegister(FloatRegister reg)
    {
        //bonus functionality
        throw new NotImplementedException();
    }

    public void moveToRegister(IntRegister reg)
    {
        Asm.emit(new OpMovRegIndReg(
            offset: -(this.number + 1) * 16,
            src: Register.rbp,
            dst: reg)
        );
    }
    
    public void moveFromRegister(FloatRegister reg, StorageClass klass)
    {
        //bonus code
        throw new NotImplementedException();
    }

    public void moveFromRegister(IntRegister reg, StorageClass klass)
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
    
}