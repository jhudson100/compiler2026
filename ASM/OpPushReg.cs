namespace ASM
{
    
    public class OpPushReg : Op
    {
        IntRegister reg;
        public OpPushReg( IntRegister reg)
        {
            this.reg=reg;
        }
        public override string ToString()
        {
            return $"pushq {this.reg}";
        }
    }
}