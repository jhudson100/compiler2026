namespace ASM
{
    
    public class OpMovConstReg : Op
    {
        long value;
        IntRegister dst;
        public OpMovConstReg( long value, IntRegister dst)
        {
            this.value=value;
            this.dst=dst;
        }
        public override string ToString()
        {
            return $"movabsq ${this.value}, {this.dst}";
        }
    }
}