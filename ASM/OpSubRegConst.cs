
namespace ASM
{
    
    public class OpSubRegConst : Op
    {
        IntRegister reg;
        int value;
        public OpSubRegConst( IntRegister reg, int value)
        {
            this.reg=reg;
            this.value=value;
        }
        public override string ToString()
        {
            return $"subq ${this.value}, {this.reg}";
        }
    }
}