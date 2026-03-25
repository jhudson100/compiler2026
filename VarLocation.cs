using ASM;

public abstract class VarLocation
{
    public abstract void copyAddressToRegister(IntRegister reg);
}

public class GlobalLocation : VarLocation
{
    static int counter = 0;
    int number;
    public GlobalLocation()
    {
        this.number = counter++;
    }
    public override void copyAddressToRegister(IntRegister reg)
    {
        //example output: mov $global0, %rax
        Asm.emit(new OpMovLabelAddrReg(
            new Label($"global{this.number}"),
            reg
        ));
    }
}

public class LocalLocation : VarLocation
{
    static int counter = 0;
    int number;
    readonly FuncdefNode declarer;
    public LocalLocation(FuncdefNode F)
    {
        this.number = counter++;
        this.declarer = F;
    }
    public static void resetCounter()
    {
        counter = 0;
    }
    public override void copyAddressToRegister(IntRegister reg)
    {
        throw new NotImplementedException();
    }
}
public class ParameterLocation : VarLocation
{
    int number;
    static int counter = 0;
    public ParameterLocation()
    {
        this.number = counter++;
    }
    public static void resetCounter()
    {
        counter=0;
    }
    public override void copyAddressToRegister(IntRegister reg)
    {
        int offset = 16 * this.number;
        Asm.emit(new OpLea(offset: offset, src: Register.rbp, dst: reg));
    }
}

public class MemberLocation : VarLocation
{
    public override void copyAddressToRegister(IntRegister reg)
    {
        throw new NotImplementedException();
    }
}
