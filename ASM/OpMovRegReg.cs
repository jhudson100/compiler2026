namespace ASM
{
    
    public class OpMovRegReg : Op
    {
        IntRegister src,dst;
        public OpMovRegReg( IntRegister src, IntRegister dst)
        {
            this.src=src;
            this.dst=dst;
        }
        public override string ToString()
        {
            return $"movq {this.src}, {this.dst}";
        }
    }
}