namespace ASM
{
    
    public class OpFMul : Op
    {
        FloatRegister left,right;
        public OpFMul( FloatRegister left, FloatRegister right)
        {
            this.left=left;
            this.right=right;
        }
        public override string ToString()
        {
            //operand order is backwards
            return $"mulsd {this.right}, {this.left}";
        }
    }
}