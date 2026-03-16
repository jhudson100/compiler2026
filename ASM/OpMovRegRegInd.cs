namespace ASM
{
    
    public class OpMovRegRegInd : Op
    {
        Register src;
        IntRegister dst;
        int offset;
        public OpMovRegRegInd( Register src, int offset, IntRegister dst)
        {
            this.src=src;
            this.offset=offset;
            this.dst=dst;
        }
        public override string ToString()
        {
            return $"movq {this.src}, {this.offset}({this.dst})";
        }
    }
}