
namespace ASM
{
    
    public class OpLea : Op
    {
        Register src;
        IntRegister dst;
        int offset;
        public OpLea( Register src, int offset, IntRegister dst)
        {
            this.src=src;
            this.offset=offset;
            this.dst=dst;
        }
        public override string ToString()
        {
            return $"lea {this.offset}({this.src}), {this.dst}";
        }
    }
}