public abstract class TreeNode
{
    public TreeNode? parent = null;

    public CFGNode entry;
    public CFGNode exit;

    public TreeNode()
    {
        this.entry = new("entry",this);
        this.exit = new("exit",this);
    }

    public abstract void setupCFG();
    public abstract List<TreeNode> getChildren();
    public abstract void typeCheck();
    public virtual void genCode()
    {
        foreach (var n in this.getChildren())
        {
            n.genCode();
        }
    }
}