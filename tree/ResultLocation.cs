using ASM;

public interface ResultLocation
{
    void moveToRegister(IntRegister reg);
    void moveFromRegister(IntRegister reg, StorageClass klass);
    void moveToRegister(FloatRegister reg);
    void moveFromRegister(FloatRegister reg, StorageClass klass);
}