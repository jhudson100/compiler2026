namespace ASM
{
    
    public class OpMovRegIndReg : Op
    {
        IntRegister src;
        Register dst;
        int offset;
        public OpMovRegIndReg( int offset, IntRegister src, Register dst)
        {
            this.src=src;
            this.offset=offset;
            this.dst=dst;
        }
        public override string ToString()
        {
            return $"movq {this.offset}({this.src}) , {this.dst}";
        }
    }
}