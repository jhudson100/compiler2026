using ASM;

public class Temporary: ResultLocation {
    public readonly int number;
    public Temporary(int number){
        this.number=number;
    }

    public void moveToRegister(Register reg)
    {
        Asm.emit(new OpMovRegIndReg(
            offset: -(this.number + 1) * 16,
            src: Register.rbp,
            dst: reg)
        );
    }
    public void moveFromRegister(Register reg, StorageClass klass)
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