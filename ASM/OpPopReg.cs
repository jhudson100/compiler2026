namespace ASM
{
    
    public class OpPopReg : Op
    {
        IntRegister reg;
        public OpPopReg( IntRegister reg)
        {
            this.reg=reg;
        }
        public override string ToString()
        {
            throw new NotImplementedException();
        }
    }
}