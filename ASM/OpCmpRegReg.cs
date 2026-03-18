
namespace ASM
{
    
    public class OpCmpRegReg : Op
    {
        IntRegister left; 
        IntRegister right;
        public OpCmpRegReg( IntRegister left, IntRegister right)
        {
            this.left=left;
            this.right=right;
        }
        public override string ToString()
        {
            //operand order is backwards
            return $"cmpq ${this.right}, {this.left}";
        }
    }
}