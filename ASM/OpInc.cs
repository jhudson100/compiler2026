

namespace ASM
{
    
    public class OpInc : Op
    {
        IntRegister reg;
        public OpInc( IntRegister reg)
        {
            this.reg=reg;
        }
        public override string ToString()
        {
            return $"incq {this.reg}";
        }
    }
}