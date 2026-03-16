namespace ASM
{
    
    public class OpAdd : Op
    {
        IntRegister left,right;
        public OpAdd( IntRegister left, IntRegister right)
        {
            this.left=left;
            this.right=right;
        }
        public override string ToString()
        {
            //operand order is backwards
            return $"addq {this.right}, {this.left}";
        }
    }
}