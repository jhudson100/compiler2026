using ASM;

public interface ResultLocation
{
    void copyToRegister(IntRegister reg, IntRegister? klass);
    void copyFromRegister(IntRegister reg, StorageClass klass);
    void copyFromRegister(IntRegister reg, IntRegister klass);

    //bonus
    void copyToRegister(FloatRegister reg, IntRegister? klass);
    void copyFromRegister(FloatRegister reg, StorageClass klass);
}