using ASM;

public abstract class VarLocation
{
    public abstract void copyAddressToRegister(IntRegister reg);
}

public class GlobalLocation : VarLocation
{
    static int counter = 0;
    public readonly Label lbl;
    public GlobalLocation()
    {
        this.lbl = new Label($"lbl{counter++}");
    }
    public GlobalLocation(Label lbl)
    {
        this.lbl=lbl;
    }
    public override void copyAddressToRegister(IntRegister reg)
    {
        //example output: mov $global0, %rax
        Asm.emit(new OpMovLabelAddrReg(
            this.lbl ,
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
