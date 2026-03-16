namespace ASM
{
    
    public class OpShiftRightLogical : Op
    {
        IntRegister reg;
        public OpShiftRightLogical( IntRegister reg)
        {
            this.reg=reg;
        }
        public override string ToString()
        {
            //operand order is backwards
            return $"shr %cl, {this.reg}";
        }
    }
}