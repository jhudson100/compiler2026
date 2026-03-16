
namespace ASM
{
    
    public class OpCmpRegImm : Op
    {
        IntRegister reg; 
        int value;
        public OpCmpRegImm( IntRegister reg, int value)
        {
            this.reg=reg;
            this.value=value;
        }
        public override string ToString()
        {
            //operand order is backwards
            return $"cmpq ${this.value}, {this.reg}";
        }
    }
}