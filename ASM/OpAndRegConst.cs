
namespace ASM
{
    
    public class OpAndRegConst : Op
    {
        IntRegister reg;
        int value;
        public OpAndRegConst( IntRegister reg, int value)
        {
            this.reg=reg;
            this.value=value;
        }
        public override string ToString()
        {
            return $"andq ${this.value}, {this.reg}";
        }
    }
}