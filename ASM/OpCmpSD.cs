
namespace ASM
{
    
    public class OpCmpSD : Op
    {
        string cc;
        FloatRegister left;
        FloatRegister right; 
        public OpCmpSD(string cc, FloatRegister left, FloatRegister right)
        {
            this.cc = cc;
            this.left = left;
            this.right = right;
        }
        public override string ToString()
        {
            return $"cmp{cc}sd ${this.right}, {this.left}";
        }
    }
}