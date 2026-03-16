
namespace ASM
{
    
    public class OpSubRegConstant : Op
    {
        IntRegister reg;
        int value;
        public OpSubRegConstant( IntRegister reg, int value)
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