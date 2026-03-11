namespace ASM
{
    public class Comment: Op
    {
        public readonly string comment;
        public Comment(string s)
        {
            this.comment=s;
        }
        public override string ToString()
        {
            return $"/* {this.comment} */";
        }
    }
}