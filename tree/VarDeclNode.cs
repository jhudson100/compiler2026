public class VardeclNode : StmtNode
{
    private VardeclNode() { }
    public static new VardeclNode parse(Tokenizer T)
    {
        if( FuncdefNode.currentFunction == null)
        {
            //we are at global scope
        } else
        {
            //we are a local
            FuncdefNode.currentFunction.numLocals++;
        }
        throw new NotImplementedException();
    }
    public static bool canParse(Tokenizer T)
    {
        throw new NotImplementedException();
    }
    public List<TreeNode> getChildNodes()
    {
        throw new NotImplementedException();
    }
    public override void typeCheck()
    {
        throw new NotImplementedException();
    }

    public override List<TreeNode> getChildren()
    {
        throw new NotImplementedException();
    }

    public override void setupCFG()
    {
        //dummy, no control here
        this.entry.addNext(this.exit);
    }
}