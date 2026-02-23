public class VardeclNode : StmtNode
{
    private VardeclNode() { }
    public static new VardeclNode parse(Tokenizer T)
    {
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
}