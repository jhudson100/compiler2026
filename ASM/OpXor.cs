namespace ASM
{
    
    public class OpXor : Op
    {
        IntRegister left,right;
        public OpXor( IntRegister left, IntRegister right)
        {
            this.left=left;
            this.right=right;
        }
        public override string ToString()
        {
            throw new NotImplementedException();
        }
    }
}