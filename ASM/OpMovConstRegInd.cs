namespace ASM
{
    
    public class OpMovConstRegInd : Op
    {
        int src;
        IntRegister dst;
        int offset;
        public OpMovConstRegInd( int src, int offset, IntRegister dst)
        {
            this.src=src;
            this.offset=offset;
            this.dst=dst;
        }
        public override string ToString()
        {
            throw new NotImplementedException();
        }
    }
}