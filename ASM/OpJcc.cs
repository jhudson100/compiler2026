
namespace ASM
{
    
    public class OpJcc : Op
    {
        string cc;
        Label target;
        public OpJcc(string cc, Label target)
        {
            this.cc=cc;
            this.target=target;
        }
        public override string ToString()
        {
            return $"j{cc} ${this.target}";
        }
    }
}