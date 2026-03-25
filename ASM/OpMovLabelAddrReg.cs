namespace ASM
{
    
    public class OpMovLabelAddrReg : Op
    {
        Label lbl;
        IntRegister dst;
        public OpMovLabelAddrReg( Label lbl, IntRegister dst)
        {
            this.lbl=lbl;
            this.dst=dst;
        }
        public override string ToString()
        {
            return $"movabsq ${this.lbl.lbl}, {this.dst}";
        }
    }
}