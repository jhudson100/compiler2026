namespace ASM
{
    
    public class OpDiv : Op
    {
        IntRegister reg;
        public OpDiv( IntRegister reg)
        {
            this.reg=reg;
        }
        public override string ToString()
        {
            return $"idiv {this.reg}";
        }
    }
}