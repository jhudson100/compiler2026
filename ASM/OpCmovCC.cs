
namespace ASM
{
    
    public class OpCmovCC : Op
    {
        string cc;
        IntRegister src;
        IntRegister dst; 
        public OpCmovCC(string cc, IntRegister src, IntRegister dst)
        {
            throw new NotImplementedException();
        }
        public override string ToString()
        {
            return $"cmov{cc} ${this.src}, {this.dst}";
        }
    }
}