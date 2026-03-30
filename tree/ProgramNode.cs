public class ProgramNode : TreeNode
{
    List<FuncdefNode> funcs = new();   
    public static ProgramNode parse(Tokenizer T)
    {
        ProgramNode p = new();
        while (true)
        {
            if( T.peek() == "FUNC" )
                p.funcs.Add(FuncdefNode.parse(T));
            else if( T.peek() == "$" )
                break;
            else
                Utils.error("Unexpected thing");
        }
        return p;
    }

    public override void setupCFG()
    {
        //nothing to do
    }
    
    public override List<TreeNode> getChildren()
    {
        List<TreeNode> tmp = new();
        tmp.AddRange(funcs);
        return tmp;
    }

    public override void typeCheck()
    {
        throw new NotImplementedException();
    }
}