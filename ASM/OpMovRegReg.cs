namespace ASM
{
    
    public class OpMovRegReg : Op
    {
        Register src,dst;
        public OpMovRegReg( Register src, Register dst)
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