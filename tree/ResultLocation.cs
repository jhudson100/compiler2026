using ASM;

public interface ResultLocation
{
    void moveToRegister(Register reg);
    void moveFromRegister(Register reg, StorageClass klass);
}